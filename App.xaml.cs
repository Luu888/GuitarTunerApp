namespace GuitarTuner;

public partial class App : Application
{
    public App(MainPage mainPage)
    {
        InitializeComponent();
        MainPage = new NavigationPage(mainPage)
        {
            BarBackgroundColor = Color.FromArgb("#101318"),
            BarTextColor = Colors.White
        };
    }
}
