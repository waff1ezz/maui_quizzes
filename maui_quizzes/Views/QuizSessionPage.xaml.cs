
using maui_quizzes.Core;
using maui_quizzes.Services;
using Microsoft.Maui.Controls.Shapes;

namespace maui_quizzes.Views;

public partial class QuizSessionPage : ContentPage
{
    private readonly List<QuestionState> _questions = new();

    private class QuestionState
    {
        public Question Question { get; set; } = null!;
        public int SelectedAnswerIndex { get; set; } = -1;
        public Button[] AnswerButtons { get; set; } = Array.Empty<Button>();
    }

    public QuizSessionPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        QuestionsContainer.Children.Clear();
        _questions.Clear();

        Quiz? quiz = State.TakingQuiz;
        State.TakingQuiz = null;

        if (quiz == null || quiz.Questions.Count == 0)
        {
            SubmitButton.IsEnabled = false;

            await DisplayAlertAsync(
                "Błąd",
                "Nie wybrano quizu lub quiz nie zawiera pytań.",
                "OK"
            );

            await Shell.Current.GoToAsync("//TakeQuizPage");
            return;
        }

        SubmitButton.IsEnabled = true;

        for (int i = 0; i < quiz.Questions.Count; i++)
            AddQuestion(quiz.Questions[i], i);
    }

    private void AddQuestion(Question question, int questionIndex)
    {
        var state = new QuestionState
        {
            Question = question,
            AnswerButtons = new Button[question.Answers.Length]
        };

        var container = new VerticalStackLayout
        {
            Spacing = 10
        };

        container.Children.Add(new Label
        {
            Text = $"Pytanie #{questionIndex + 1}",
            FontSize = 18,
            FontAttributes = FontAttributes.Bold
        });

        container.Children.Add(new Label
        {
            Text = question.Content,
            FontSize = 15,
            Margin = new Thickness(0, 0, 0, 15)
        });

        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 8,
            RowSpacing = 8
        };

        for (int i = 0; i < question.Answers.Length; i++)
        {
            int index = i;
            int row = i / 2;
            int column = i % 2;

            if (grid.RowDefinitions.Count <= row)
                grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

            var button = new Button
            {
                Text = $"{(char)('A' + i)}. {question.Answers[i]}",
                BackgroundColor = Colors.LightGray,
                TextColor = Colors.Black,
                CornerRadius = 8
            };

            button.Clicked += (s, e) =>
            {
                SelectAnswer(state, index);
            };

            state.AnswerButtons[i] = button;

            grid.Add(button, column, row);
        }

        container.Children.Add(grid);

        var border = new Border
        {
            Stroke = Colors.Black,
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle
            {
                CornerRadius = 12
            },
            Padding = 20,
            Content = container
        };

        _questions.Add(state);
        QuestionsContainer.Children.Add(border);
    }

    private void SelectAnswer(QuestionState question, int answerIndex)
    {
        question.SelectedAnswerIndex = answerIndex;

        for (int i = 0; i < question.AnswerButtons.Length; i++)
        {
            bool selected = i == answerIndex;

            question.AnswerButtons[i].BackgroundColor = selected
                ? Colors.SteelBlue
                : Colors.LightGray;

            question.AnswerButtons[i].TextColor = selected
                ? Colors.White
                : Colors.Black;
        }
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        int unanswered = _questions.Count(q => q.SelectedAnswerIndex == -1);

        if (unanswered > 0)
        {
            await DisplayAlertAsync(
                "Nieukończony quiz",
                $"Pozostało pytań bez odpowiedzi: {unanswered}.",
                "OK"
            );

            return;
        }

        int correctAnswers = _questions.Count(q =>
            q.SelectedAnswerIndex == q.Question.CorrectAnswerIndex
        );

        int totalQuestions = _questions.Count;

        int percentage = (int)Math.Round(
            correctAnswers * 100.0 / totalQuestions
        );

        await DisplayAlertAsync(
            "Wynik quizu",
            $"Poprawne odpowiedzi: {correctAnswers}/{totalQuestions}\n" +
            $"Wynik: {percentage}%",
            "OK"
        );

        await Shell.Current.GoToAsync("//TakeQuizPage");
    }
}
