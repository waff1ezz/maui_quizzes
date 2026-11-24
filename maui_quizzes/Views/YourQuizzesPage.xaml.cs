
using maui_quizzes.Core;
using maui_quizzes.Services;
using Microsoft.Maui.Controls.Shapes;

namespace maui_quizzes.Views;

public partial class YourQuizzesPage : ContentPage
{
    public YourQuizzesPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (State.CurrentUser == null)
            return;

        State.CurrentUser.Quizzes =
            (await Database.FetchUserQuizzes(State.CurrentUser.Id)).ToArray();

        DisplayQuizzes();
    }

    private void DisplayQuizzes()
    {
        QuizzesContainer.Children.Clear();

        foreach (var quiz in State.CurrentUser!.Quizzes)
        {
            var info = new VerticalStackLayout
            {
                Spacing = 5
            };

            info.Children.Add(new Label
            {
                Text = quiz.Name,
                FontAttributes = FontAttributes.Bold,
                FontSize = 20,
                Margin = new Thickness(0, 0, 0, 10)
            });

            info.Children.Add(new Label
            {
                Text = $"Kod quizu: {quiz.Code}"
            });

            info.Children.Add(new Label
            {
                Text = $"Otwarcia: {quiz.Openings}"
            });

            info.Children.Add(new Label
            {
                Text = $"Utworzono: {quiz.CreatedAt.ToLocalTime():dd/MM/yyyy}"
            });

            var editButton = new ImageButton
            {
                Padding = 8,
                CornerRadius = 8,
                VerticalOptions = LayoutOptions.Start,
                Source = "sliders_horizontal.png",
                BackgroundColor = Colors.LightGray
            };

            editButton.Clicked += async (s, e) =>
            {
                State.EditingQuiz = quiz;
                await Shell.Current.GoToAsync("//CreateQuizPage");
            };

            var grid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto)
                }
            };

            grid.Add(info, 0, 0);
            grid.Add(editButton, 1, 0);

            var border = new Border
            {
                Stroke = Colors.Black,
                StrokeThickness = 1,
                StrokeShape = new RoundRectangle { CornerRadius = 12 },
                Padding = 20,
                Content = grid
            };

            QuizzesContainer.Children.Add(border);
        }
    }

    private async void NavigateToCreateQuizPage(object sender, EventArgs e)
    {
        State.EditingQuiz = null;
        await Shell.Current.GoToAsync("//CreateQuizPage");
    }
}
