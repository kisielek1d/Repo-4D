using Microsoft.Maui.Controls;
using System.Collections.Generic;

namespace PracticeConvertersMauiApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BooksCollectionView.ItemsSource = new List<BookModel>
            {
                new BookModel { Title = "W pustyni i w puszczy", IsAvailable = true },
                new BookModel { Title = "Pan Tadeusz", IsAvailable = false },
                new BookModel { Title = "Lalka", IsAvailable = true }
            };
        }
    }

    public class BookModel
    {
        public string Title { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }
}