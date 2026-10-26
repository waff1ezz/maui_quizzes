using maui_quizzes.Core;

namespace maui_quizzes.Views;

public partial class YourQuizzesPage : ContentPage
{
	public Quiz[] Quizzes { get; set; } = [];
	public YourQuizzesPage()
	{
		InitializeComponent();
	}

	public void NavigateToCreateQuizPage(object sender, EventArgs e)
	{
		Shell.Current.GoToAsync("//CreateQuizPage");
	}
}