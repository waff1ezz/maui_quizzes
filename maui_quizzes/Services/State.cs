using maui_quizzes.Core;

namespace maui_quizzes.Services;

public class State
{
    public static User? CurrentUser { get; set; }
    public static Quiz? EditingQuiz { get; set; }
    public static Quiz? TakingQuiz { get; set; }
}