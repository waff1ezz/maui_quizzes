using maui_quizzes.Core;
using System.ComponentModel;
using maui_quizzes.Services;

namespace maui_quizzes.Views;

public partial class SignInPage : ContentPage
{
    public SigningData Data { get; set; } = new();

	public SignInPage()
	{
		InitializeComponent();
        BindingContext = Data;
    }

    public async void NavigateToSignUpPage(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//SignUpPage");
	}

	public async void Submit(object sender, EventArgs e)
	{
        var user = await Database.FetchUser(Data.Username, Data.Password);
        if (user == null)
        {
            await DisplayAlertAsync("Błąd!", "Niepoprawna nazwa użytkownika lub hasło.", "OK");
            return;
        }

        State.CurrentUser = user;

        await Shell.Current.GoToAsync("//TakeQuizPage");
	}

    /* *** */

    public class SigningData : INotifyPropertyChanged
    {
        private string _password = string.Empty;
        private string _username = string.Empty;


        public string Username
        {
            get => _username;
            set
            {
                if (value == _username)
                {
                    return;
                }

                _username = value;
                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(nameof(Username))
                );
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (value == _password)
                {
                    return;
                }

                _password = value;
                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(nameof(Password))
                );
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}