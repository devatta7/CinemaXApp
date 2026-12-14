namespace CinemaX;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new LoginForm());   // the app starts with the login screen
    }
}
