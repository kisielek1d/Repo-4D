using ConvertersPracticeMauiApp.Data;
using System.Collections.ObjectModel;

namespace ConvertersPracticeMauiApp
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Book> Library { get; set; }

        private Book? currentBook;

        public Book? SelectedBook
        {
            get => currentBook;
            set
            {
                currentBook = value;
                OnPropertyChanged();
            }
        }

        public MainPage()
        {
            Library = new ObservableCollection<Book>
            {
                new Book
                {
                    Title = "Mały książę",
                    IsAvaible = true
                },
                new Book
                {
                    Title = "Granica",
                    IsAvaible = false
                },
                new Book
                {
                    Title = "Lalka",
                    IsAvaible = true
                }
            };

            SelectedBook = Library.First();

            InitializeComponent();
        }
    }
}