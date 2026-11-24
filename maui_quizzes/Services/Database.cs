using SQLite;
using System.Globalization;
using System.Text.Json;
using maui_quizzes.Core;

namespace maui_quizzes.Services;

public class Database
{
    public static SQLiteAsyncConnection Raw { get; } = new SQLiteAsyncConnection(
        Path.Combine(FileSystem.AppDataDirectory, "database.sqlite")
    );

    private class QuizRow
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int Openings { get; set; }
        public string CreatedAt { get; set; }
    }

    private class QuestionRow
    {
        public int Id { get; set; }
        public int QuizId { get; set; }
        public string Content { get; set; }
        public string Answers { get; set; }
        public int CorrectAnswerIndex { get; set; }
    }

    private class UserRow
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public static async Task Init()
    {
        await Raw.ExecuteAsync("PRAGMA foreign_keys = ON;");

        await Raw.ExecuteAsync("""
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                Password TEXT NOT NULL
            );
        """);

        await Raw.ExecuteAsync("""
            CREATE TABLE IF NOT EXISTS Quizzes (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId INTEGER NOT NULL,
                Code TEXT NOT NULL UNIQUE,
                Name TEXT NOT NULL,
                Openings INTEGER NOT NULL DEFAULT 0,
                CreatedAt TEXT NOT NULL,
                FOREIGN KEY (UserId) REFERENCES Users(Id)
                    ON DELETE CASCADE
            );
        """);

        await Raw.ExecuteAsync("""
            CREATE TABLE IF NOT EXISTS Questions (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                QuizId INTEGER NOT NULL,
                Content TEXT NOT NULL,
                Answers TEXT NOT NULL,
                CorrectAnswerIndex INTEGER NOT NULL,
                FOREIGN KEY (QuizId) REFERENCES Quizzes(Id)
                    ON DELETE CASCADE
            );
        """);
    }

    private static Quiz MapQuiz(QuizRow row)
    {
        return new Quiz(
            row.Name,
            row.Code,
            row.Openings,
            DateTime.Parse(
                row.CreatedAt,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind
            ),
            new List<Question>()
        )
        {
            Id = row.Id
        };
    }

    private static Question MapQuestion(QuestionRow row)
    {
        return new Question(
            row.Content,
            JsonSerializer.Deserialize<string[]>(row.Answers) ?? Array.Empty<string>(),
            row.CorrectAnswerIndex
        )
        {
            Id = row.Id
        };
    }

    public static async Task<List<Quiz>> FetchUserQuizzes(int userId)
    {
        var rows = await Raw.QueryAsync<QuizRow>(
            "SELECT * FROM Quizzes WHERE UserId = ?",
            userId
        );

        var quizzes = new List<Quiz>();

        foreach (var row in rows)
        {
            var quiz = MapQuiz(row);
            quiz.Questions = await FetchQuizQuestions(quiz.Id);
            quizzes.Add(quiz);
        }

        return quizzes;
    }

    public static async Task<int> CreateQuiz(int userId, Quiz quiz)
    {
        await Raw.ExecuteAsync("""
            INSERT INTO Quizzes (UserId, Code, Name, Openings, CreatedAt)
            VALUES (?, ?, ?, ?, ?)
        """,
            userId,
            quiz.Code,
            quiz.Name,
            quiz.Openings,
            quiz.CreatedAt.ToString("O", CultureInfo.InvariantCulture)
        );

        int quizId = (int)await Raw.ExecuteScalarAsync<long>(
            "SELECT last_insert_rowid();"
        );

        quiz.Id = quizId;

        foreach (var question in quiz.Questions)
            await CreateQuestion(quizId, question);

        return quizId;
    }

    public static async Task<bool> UpdateQuiz(int quizId, Quiz quiz)
    {
        int affected = await Raw.ExecuteAsync("""
            UPDATE Quizzes
            SET Code = ?, Name = ?, Openings = ?, CreatedAt = ?
            WHERE Id = ?
        """,
            quiz.Code,
            quiz.Name,
            quiz.Openings,
            quiz.CreatedAt.ToString("O", CultureInfo.InvariantCulture),
            quizId
        );

        return affected > 0;
    }

    public static async Task<bool> DeleteQuiz(int quizId)
    {
        int affected = await Raw.ExecuteAsync(
            "DELETE FROM Quizzes WHERE Id = ?",
            quizId
        );

        return affected > 0;
    }

    public static async Task<int> CreateUser(string username, string password)
    {
        await Raw.ExecuteAsync(
            """
            INSERT INTO Users (Username, Password)
            VALUES (?, ?)
            """,

            username,
            password
        );

        return (int)await Raw.ExecuteScalarAsync<long>(
            "SELECT last_insert_rowid();"
        );
    }

    public static async Task<User?> FetchUser(string username, string password)
    {
        var rows = await Raw.QueryAsync<UserRow>(
            "SELECT * FROM Users WHERE Username = ? AND Password = ? LIMIT 1",
            username,
            password
        );

        if (rows.Count == 0)
            return null;

        var row = rows[0];
        var quizzes = await FetchUserQuizzes(row.Id);

        return new User(row.Username, row.Password, quizzes.ToArray())
        {
            Id = row.Id
        };
    }

    public static async Task<List<Question>> FetchQuizQuestions(int quizId)
    {
        var rows = await Raw.QueryAsync<QuestionRow>(
            "SELECT * FROM Questions WHERE QuizId = ?",
            quizId
        );

        return rows.Select(MapQuestion).ToList();
    }

    public static async Task<int> CreateQuestion(int quizId, Question question)
    {
        string answersJson = JsonSerializer.Serialize(question.Answers);

        await Raw.ExecuteAsync("""
            INSERT INTO Questions (QuizId, Content, Answers, CorrectAnswerIndex)
            VALUES (?, ?, ?, ?)
        """,
            quizId,
            question.Content,
            answersJson,
            question.CorrectAnswerIndex
        );

        int questionId = (int)await Raw.ExecuteScalarAsync<long>(
            "SELECT last_insert_rowid();"
        );

        question.Id = questionId;

        return questionId;
    }

    public static async Task<bool> UpdateQuestion(int questionId, Question question)
    {
        string answersJson = JsonSerializer.Serialize(question.Answers);

        int affected = await Raw.ExecuteAsync("""
            UPDATE Questions
            SET Content = ?, Answers = ?, CorrectAnswerIndex = ?
            WHERE Id = ?
        """,
            question.Content,
            answersJson,
            question.CorrectAnswerIndex,
            questionId
        );

        return affected > 0;
    }

    public static async Task<bool> DeleteQuestion(int questionId)
    {
        int affected = await Raw.ExecuteAsync(
            "DELETE FROM Questions WHERE Id = ?",
            questionId
        );

        return affected > 0;
    }


    public static async Task ReplaceQuizQuestions(int quizId, List<Question> questions)
    {
        await Raw.ExecuteAsync(
            "DELETE FROM Questions WHERE QuizId = ?",
            quizId
        );

        foreach (var question in questions)
            await CreateQuestion(quizId, question);
    }

    public static async Task<Quiz?> FetchQuizByCode(string code)
    {
        var rows = await Raw.QueryAsync<QuizRow>(
            "SELECT * FROM Quizzes WHERE Code COLLATE NOCASE = ? LIMIT 1",
            code
        );

        if (rows.Count == 0)
            return null;

        var quiz = MapQuiz(rows[0]);

        quiz.Questions = await FetchQuizQuestions(quiz.Id);

        return quiz;
    }

    public static async Task<bool> IncrementQuizOpenings(int quizId)
    {
        int affected = await Raw.ExecuteAsync(
            "UPDATE Quizzes SET Openings = Openings + 1 WHERE Id = ?",
            quizId
        );

        return affected > 0;
    }

    public static async Task<bool> UpdateUsername(int userId, string username)
    {
        long existing = await Raw.ExecuteScalarAsync<long>(
            "SELECT COUNT(*) FROM Users WHERE Username = ? COLLATE NOCASE AND Id != ?",
            username,
            userId
        );

        if (existing > 0)
            return false;

        int affected = await Raw.ExecuteAsync(
            "UPDATE Users SET Username = ? WHERE Id = ?",
            username,
            userId
        );

        return affected > 0;
    }

    public static async Task<bool> UpdatePassword(int userId, string passwordHash)
    {
        int affected = await Raw.ExecuteAsync(
            "UPDATE Users SET Password = ? WHERE Id = ?",
            passwordHash,
            userId
        );

        return affected > 0;
    }

}