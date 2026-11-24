using maui_quizzes.Core;
using maui_quizzes.Services;

namespace maui_quizzes.Views;

public partial class TakeQuizPage : ContentPage
{
    public TakeQuizPage()
    {
        InitializeComponent();
    }

    private async void RunQuiz(object sender, EventArgs e)
    {
        string code = QuizCodeEntry.Text?.Trim().ToUpperInvariant() ?? "";

        if (code.Length != 8)
        {
            await DisplayAlertAsync(
                "Błąd",
                "Kod quizu musi mieć 8 znaków.",
                "OK"
            );

            return;
        }

        RunButton.IsEnabled = false;

        try
        {
            Quiz? quiz = await Database.FetchQuizByCode(code);

            if (quiz == null)
            {
                await DisplayAlertAsync(
                    "Nie znaleziono quizu",
                    "Quiz o podanym kodzie nie istnieje.",
                    "OK"
                );

                return;
            }

            if (quiz.Questions.Count == 0)
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Ten quiz nie zawiera żadnych pytań.",
                    "OK"
                );

                return;
            }

            bool updated = await Database.IncrementQuizOpenings(quiz.Id);

            if (!updated)
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Nie udało się uruchomić quizu.",
                    "OK"
                );

                return;
            }

            quiz.Openings++;

            State.TakingQuiz = quiz;

            await Shell.Current.GoToAsync("//QuizSessionPage");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Błąd",
                ex.Message,
                "OK"
            );
        }
        finally
        {
            RunButton.IsEnabled = true;
        }
    }
}