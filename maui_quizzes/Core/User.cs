namespace maui_quizzes.Core;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public Quiz[] Quizzes { get; set; }

    public User(string username, string password, Quiz[] quizzes)
    {
        Username = username;
        Password = password;
        Quizzes = quizzes;
    }
}