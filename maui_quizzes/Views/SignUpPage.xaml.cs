using maui_quizzes.Services;
using System.ComponentModel;

namespace maui_quizzes.Views;

public partial class SignUpPage : ContentPage
{
    public SigningData Data { get; set; } = new SigningData();
    public SignUpPage()
	{
		InitializeComponent();
        BindingContext = Data;
	}

    public void NavigateToSignInPage(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("//SignInPage");
    }

    public async void Submit(object sender, EventArgs e)
    {
        if (Data.Password != Data.RepeatedPassword)
        {
            await DisplayAlertAsync("Błąd!", "Hasło i potwierdzenie hasła nie są zgodne.", "OK");
        }

        await Database.CreateUser(Data.Username, Data.Password);
        await Shell.Current.GoToAsync("//SignInPage");
    }

    /* *** */

    public class SigningData : INotifyPropertyChanged
    {
        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _repeatedPassword = string.Empty;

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

        public string RepeatedPassword
        {
            get => _repeatedPassword;
            set
            {
                if (value == _repeatedPassword)
                {
                    return;
                }

                _repeatedPassword = value;
                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(nameof(RepeatedPassword))
                );
            }
        }


        public event PropertyChangedEventHandler? PropertyChanged;
    }
}