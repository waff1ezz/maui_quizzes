namespace maui_quizzes.Core;

public class Quiz
{
    public int Id { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public int Openings { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<Question> Questions { get; set; }

    public Quiz(
        string name,
        string code,
        int openings,
        DateTime createdAt,
        List<Question> questions
    )
    {
        Name = name;
        Code = code;
        Openings = openings;
        CreatedAt = createdAt;
        Questions = questions;
    }
}