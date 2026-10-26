namespace maui_quizzes 
{
    public partial class AppShell : Shell 
    {
        public AppShell() 
        {
            InitializeComponent();
        }

        public void SignOut(object sender, EventArgs e)
        {
            Current.GoToAsync("//SignInPage");
        }
    }
}
