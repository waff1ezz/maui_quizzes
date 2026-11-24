
using maui_quizzes.Core;
using maui_quizzes.Services;
using Microsoft.Maui.Controls.Shapes;

namespace maui_quizzes.Views;

public partial class CreateQuizPage : ContentPage
{
    private Quiz? _quiz;
    private readonly List<QuestionEditor> _questions = new();

    private class QuestionEditor
    {
        public VerticalStackLayout Container { get; set; } = null!;
        public Editor Content { get; set; } = null!;
        public Entry[] Answers { get; set; } = null!;
        public int CorrectAnswerIndex { get; set; } = -1;
    }

    public CreateQuizPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _questions.Clear();
        QuestionsContainer.Children.Clear();

        QuizNameEntry.Text = "";
        SaveButton.Text = "Utwórz quiz";
        DeleteButton.IsVisible = false;

        _quiz = State.EditingQuiz;
        State.EditingQuiz = null;

        if (_quiz == null)
        {
            AddQuestion();
        }
        else
        {
            QuizNameEntry.Text = _quiz.Name;

            SaveButton.Text = "Zapisz";
            DeleteButton.IsVisible = true;

            foreach (var question in _quiz.Questions)
                AddQuestion(question);
        }
    }

    private void OnAddQuestionClicked(object sender, EventArgs e)
    {
        AddQuestion();
    }

    private void AddQuestion(Question? question = null)
    {
        var editor = new QuestionEditor
        {
            Container = new VerticalStackLayout
            {
                Spacing = 10
            },

            Content = new Editor
            {
                Placeholder = "Treść pytania",
                AutoSize = EditorAutoSizeOption.TextChanges,
                MaximumHeightRequest = 120,
                Text = question?.Content
            },

            Answers = new Entry[4],
            CorrectAnswerIndex = question?.CorrectAnswerIndex ?? -1
        };

        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 10,
            RowSpacing = 5
        };

        string groupName = Guid.NewGuid().ToString();

        for (int i = 0; i < 4; i++)
        {
            int index = i;

            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

            var radio = new RadioButton
            {
                GroupName = groupName,
                Value = i,
                IsChecked = question?.CorrectAnswerIndex == i,
                VerticalOptions = LayoutOptions.Center
            };

            radio.CheckedChanged += (s, e) =>
            {
                if (e.Value)
                    editor.CorrectAnswerIndex = index;
            };

            var entry = new Entry
            {
                Placeholder = $"Odpowiedź {(char)('A' + i)}",
                Text = question != null && i < question.Answers.Length
                    ? question.Answers[i]
                    : null
            };

            editor.Answers[i] = entry;

            grid.Add(radio, 0, i);
            grid.Add(entry, 1, i);
        }

        editor.Container.Children.Add(editor.Content);
        editor.Container.Children.Add(grid);

        var deleteButton = new Button
        {
            Text = "Usuń pytanie",
            BackgroundColor = Colors.LightGray,
            TextColor = Colors.Black,
            CornerRadius = 8
        };

        var border = new Border
        {
            Stroke = Colors.Black,
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle
            {
                CornerRadius = 12
            },
            Padding = 20,
            Content = editor.Container
        };

        deleteButton.Clicked += (s, e) =>
        {
            _questions.Remove(editor);
            QuestionsContainer.Children.Remove(border);
        };

        editor.Container.Children.Add(deleteButton);

        _questions.Add(editor);
        QuestionsContainer.Children.Add(border);
    }

    private List<Question>? ValidateQuestions()
    {
        var result = new List<Question>();

        foreach (var editor in _questions)
        {
            string content = editor.Content.Text?.Trim() ?? "";

            if (content.Length < 2 || content.Length > 300)
                return null;

            string[] answers = editor.Answers
                .Select(a => a.Text?.Trim() ?? "")
                .ToArray();

            if (answers.Any(a => a.Length < 2 || a.Length > 100))
                return null;

            if (editor.CorrectAnswerIndex < 0 ||
                editor.CorrectAnswerIndex >= editor.Answers.Length)
                return null;

            result.Add(new Question(
                content,
                answers,
                editor.CorrectAnswerIndex
            ));
        }

        return result;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        string name = QuizNameEntry.Text?.Trim() ?? "";

        if (name.Length < 1 || name.Length > 50)
        {
            await DisplayAlertAsync(
                "Błąd",
                "Nazwa quizu musi mieć od 2 do 50 znaków.",
                "OK"
            );

            return;
        }

        var questions = ValidateQuestions();

        if (questions == null || questions.Count == 0)
        {
            await DisplayAlertAsync(
                "Błąd",
                "Sprawdź pytania, odpowiedzi i zaznaczone poprawne odpowiedzi.",
                "OK"
            );

            return;
        }

        if (_quiz == null)
        {
            if (State.CurrentUser == null)
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Brak zalogowanego użytkownika.",
                    "OK"
                );

                return;
            }

            var quiz = new Quiz(
                name,
                Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
                0,
                DateTime.UtcNow,
                questions
            );

            await Database.CreateQuiz(State.CurrentUser.Id, quiz);
        }
        else
        {
            _quiz.Name = name;
            _quiz.Questions = questions;

            bool updated = await Database.UpdateQuiz(_quiz.Id, _quiz);

            if (!updated)
            {
                await DisplayAlertAsync(
                    "Błąd",
                    "Nie udało się zaktualizować quizu.",
                    "OK"
                );

                return;
            }

            await Database.ReplaceQuizQuestions(_quiz.Id, questions);
        }

        await DisplayAlertAsync(
            "Sukces",
            _quiz == null
                ? "Quiz został utworzony."
                : "Quiz został zaktualizowany.",
            "OK"
        );

        State.EditingQuiz = null;
        await Shell.Current.GoToAsync("//YourQuizzesPage");
    }

    private async void OnDeleteQuizClicked(object sender, EventArgs e)
    {
        if (_quiz == null)
            return;

        bool confirmed = await DisplayAlertAsync(
            "Usuń quiz",
            "Czy na pewno chcesz usunąć ten quiz?",
            "Usuń",
            "Anuluj"
        );

        if (!confirmed)
            return;

        bool deleted = await Database.DeleteQuiz(_quiz.Id);

        if (!deleted)
        {
            await DisplayAlertAsync(
                "Błąd",
                "Nie udało się usunąć quizu.",
                "OK"
            );

            return;
        }

        if (State.CurrentUser != null)
        {
            State.CurrentUser.Quizzes = State.CurrentUser.Quizzes
                .Where(q => q.Id != _quiz.Id)
                .ToArray();
        }

        await DisplayAlertAsync(
            "Sukces",
            "Quiz został usunięty.",
            "OK"
        );

        State.EditingQuiz = null;
        await Shell.Current.GoToAsync("//YourQuizzesPage");
    }
}
