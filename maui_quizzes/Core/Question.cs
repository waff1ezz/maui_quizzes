namespace maui_quizzes.Core;

public class Question
{
    public int Id { get; set; }
    public string Content { get; set; }
    public string[] Answers { get; set; }
    public int CorrectAnswerIndex { get; set; }

    public Question(string content, string[] answers, int correctAnswerIndex)
    {
        Content = content;
        Answers = answers;
        CorrectAnswerIndex = correctAnswerIndex;
    }
}