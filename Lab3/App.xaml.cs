namespace Lab3;

public partial class App : Application
{
    public App(IServiceProvider services)
    {
        InitializeComponent();
        var vm = services.GetService<MainPageViewModel>();
        var main = new MainPage();
        main.BindingContext = vm;
        MainPage = new NavigationPage(main);
    }
}
