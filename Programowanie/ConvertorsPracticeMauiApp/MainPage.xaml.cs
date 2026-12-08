namespace ConvertersPracticeMauiApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BooksCollection.ItemsSource = new List<Book>
            {
                new Book { Title = "W pustyni i w puszczy", IsAvailable = true },
                new Book { Title = "Pan Tadeusz", IsAvailable = false },
                new Book { Title = "Lalka", IsAvailable = true }
            };
        }
    }
}