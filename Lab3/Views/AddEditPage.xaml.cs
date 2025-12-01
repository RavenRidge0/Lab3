namespace Lab3;
public partial class AddEditPage : ContentPage
{
    public AddEditPage() => InitializeComponent();

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // прості валідації можна додати тут
        await Navigation.PopAsync();
    }
}
