using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Lab3.Models;
using Microsoft.Maui.Storage;
using System.Linq;
using System.Collections.Generic;

namespace Lab3
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        private readonly JsonDispatcher _dispatcher;
        public ObservableCollection<Record> Records { get; } = new ObservableCollection<Record>();


        private string _filePath;
        public string FilePath
        {
            get => _filePath;
            set { _filePath = value; OnPropertyChanged(); }
        }


        private string _searchQuery;
        public string SearchQuery { get => _searchQuery; set { _searchQuery = value; OnPropertyChanged(); ApplyFilters(); } }


        private string _categoryFilter;
        public string CategoryFilter { get => _categoryFilter; set { _categoryFilter = value; OnPropertyChanged(); ApplyFilters(); } }


        private int? _minQuantityFilter;
        public int? MinQuantityFilter { get => _minQuantityFilter; set { _minQuantityFilter = value; OnPropertyChanged(); ApplyFilters(); } }


        private List<Record> _allRecords = new List<Record>();


        public ICommand OpenFileCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ExportOriginalCommand { get; }

        public MainPageViewModel(JsonDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
            OpenFileCommand = new Command(async () => await OpenFileAsync());
            SaveCommand = new Command(async () => await SaveFileAsync());
            AddCommand = new Command(async () => await AddRecordAsync());
            EditCommand = new Command<Record>(async r => await EditRecordAsync(r));
            DeleteCommand = new Command<Record>(DeleteRecord);
            ExportOriginalCommand = new Command(async () => await ExportOriginalAsync());


            // Демонстраційні дані
            _allRecords = new List<Record>
            {
                new Record { Name = "Item A", Category = "Alpha", Quantity = 5, Price = 10.5m },
                new Record { Name = "Item B", Category = "Beta", Quantity = 2, Price = 20m },
                new Record { Name = "Item C", Category = "Alpha", Quantity = 12, Price = 5m }
            };
            RefreshViewFromAll();
        }


        private void RefreshViewFromAll()
        {
            Records.Clear();
            foreach (var r in _allRecords)
                Records.Add(r);
        }


        private void ApplyFilters()
        {
            var q = _allRecords.AsEnumerable();


            // Критерій 1: пошук по імені (регістр-ігноруючий)
            if (!string.IsNullOrWhiteSpace(SearchQuery))
                q = q.Where(x => x.Name != null && x.Name.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase));


            // Критерій 2: категорія
            if (!string.IsNullOrWhiteSpace(CategoryFilter))
                q = q.Where(x => x.Category != null && x.Category.Equals(CategoryFilter, StringComparison.OrdinalIgnoreCase));


            // Критерій 3: мінімальна кількість
            if (MinQuantityFilter.HasValue)
                q = q.Where(x => x.Quantity >= MinQuantityFilter.Value);


            Records.Clear();
            foreach (var r in q)
                Records.Add(r);
        }
        public async Task OpenFileAsync()
        {
            try
            {
                var pick = await FilePicker.PickAsync(new PickOptions { PickerTitle = "Відкрити JSON файл", FileTypes = FilePickerFileType.Json });
                if (pick == null) return;
                FilePath = pick.FullPath;
                var list = await _dispatcher.LoadFromFileAsync(FilePath);
                _allRecords = list;
                ApplyFilters();
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert("Помилка", ex.Message, "OK");
            }
        }
        public async Task SaveFileAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(FilePath))
                {
                    var save = await FilePicker.PickSaveFileAsync(new PickOptions { PickerTitle = "Зберегти як...", FileTypes = FilePickerFileType.Json, SuggestedFileName = "data.json" });
                    if (save == null) return;
                    FilePath = save.FullPath;
                }


                await _dispatcher.SaveToFileAsync(FilePath, _allRecords);
                await App.Current.MainPage.DisplayAlert("Готово", "Файл збережено", "OK");
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert("Помилка", ex.Message, "OK");
            }
        }

        private async Task AddRecordAsync()
        {
            var page = new AddEditPage();
            var newRec = new Record();
            page.BindingContext = newRec;
            await App.Current.MainPage.Navigation.PushAsync(page);


            // Після повороту назад — якщо користувач заповнив ім'я — додаємо
            page.Disappearing += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(newRec.Name))
                {
                    _allRecords.Add(newRec);
                    ApplyFilters();
                }
            };
        }

        private async Task EditRecordAsync(Record rec)
        {
            if (rec == null) return;
            var clone = new Record
            {
                Id = rec.Id,
                Name = rec.Name,
                Category = rec.Category,
                Quantity = rec.Quantity,
                Price = rec.Price,
                Date = rec.Date
            };


            var page = new AddEditPage();
            page.BindingContext = clone;
            await App.Current.MainPage.Navigation.PushAsync(page);


            page.Disappearing += (s, e) =>
            {
                // якщо ім'я не порожнє — оновлюємо
                if (!string.IsNullOrWhiteSpace(clone.Name))
                {
                    var idx = _allRecords.FindIndex(x => x.Id == rec.Id);
                    if (idx >= 0)
                    {
                        _allRecords[idx] = clone;
                        ApplyFilters();
                    }
                }
            };
        }

        private void DeleteRecord(Record rec)
        {
            if (rec == null) return;
            _allRecords.RemoveAll(x => x.Id == rec.Id);
            ApplyFilters();
        }


        private async Task ExportOriginalAsync()
        {
            // Вивантаження в незмінний файл — пропонуємо зберегти копію
            try
            {
                var save = await FilePicker.PickSaveFileAsync(new PickOptions { PickerTitle = "Експорт (копія)", FileTypes = FilePickerFileType.Json, SuggestedFileName = "export.json" });
                if (save == null) return;
                await _dispatcher.SaveToFileAsync(save.FullPath, _allRecords);
                await App.Current.MainPage.DisplayAlert("Експорт", "Копія збережена", "OK");
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert("Помилка", ex.Message, "OK");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}