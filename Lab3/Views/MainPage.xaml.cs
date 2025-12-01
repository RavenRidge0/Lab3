using Microsoft.Maui.Controls;
using Lab3.Models;


namespace Lab3
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();


            // Обробник подвійного натискання / редагування
            RecordsView.SelectionChanged += async (s, e) =>
            {
                var rec = e.CurrentSelection.FirstOrDefault() as Record;
                if (rec != null)
                {
                    await Navigation.PushAsync(new AddEditPage { BindingContext = rec });
                }
            };
        }
    }
}