namespace maui_quizzes.Views;

public partial class TakeQuizPage : ContentPage
{
	public TakeQuizPage()
	{
		InitializeComponent();
	}

	public async void RunQuiz(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//QuizSessionPage");
	}
}