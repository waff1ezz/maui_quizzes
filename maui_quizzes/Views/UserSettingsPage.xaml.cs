
using maui_quizzes.Services;

namespace maui_quizzes.Views;

public partial class UserSettingsPage : ContentPage
{
    public UserSettingsPage()
    {
        InitializeComponent();
    }

    private async void OnChangeUsernameClicked(object sender, EventArgs e)
    {
        if (State.CurrentUser == null)
            return;

        string username = UsernameEntry.Text?.Trim() ?? "";

        if (username.Length < 3 || username.Length > 30)
        {
            await DisplayAlertAsync(
                "Błąd",
                "Nazwa użytkownika musi mieć od 3 do 30 znaków.",
                "OK"
            );

            return;
        }

        bool updated = await Database.UpdateUsername(
            State.CurrentUser.Id,
            username
        );

        if (!updated)
        {
            await DisplayAlertAsync(
                "Błąd",
                "Ta nazwa użytkownika jest już zajęta lub nie udało się jej zmienić.",
                "OK"
            );

            return;
        }

        State.CurrentUser.Username = username;
        UsernameEntry.Text = "";

        await DisplayAlertAsync(
            "Sukces",
            "Nazwa użytkownika została zmieniona.",
            "OK"
        );
    }

    private async void OnChangePasswordClicked(object sender, EventArgs e)
    {
        if (State.CurrentUser == null)
            return;

        string password = PasswordEntry.Text ?? "";

        if (password.Length < 8 || password.Length > 128)
        {
            await DisplayAlertAsync(
                "Błąd",
                "Hasło musi mieć od 8 do 128 znaków.",
                "OK"
            );

            return;
        }

        bool updated = await Database.UpdatePassword(
            State.CurrentUser.Id,
            password
        );

        if (!updated)
        {
            await DisplayAlertAsync(
                "Błąd",
                "Nie udało się zmienić hasła.",
                "OK"
            );

            return;
        }

        State.CurrentUser.Password = password;
        PasswordEntry.Text = "";

        await DisplayAlertAsync(
            "Sukces",
            "Hasło zostało zmienione.",
            "OK"
        );
    }
}
