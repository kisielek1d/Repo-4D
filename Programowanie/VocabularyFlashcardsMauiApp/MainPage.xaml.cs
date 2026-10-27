using System.Collections.ObjectModel;

namespace VocabularyFlashcardsMauiApp
{
    public class Flashcard
    {
        public string English { get; set; } = string.Empty;
        public string Polish { get; set; } = string.Empty;
    }

    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Flashcard> Flashcards { get; set; }

        public MainPage()
        { 
            Flashcards = new ObservableCollection<Flashcard>
            {
                new Flashcard { English = "apple", Polish = "jabłko" },
                new Flashcard { English = "house", Polish = "dom" },
                new Flashcard { English = "dog", Polish = "pies" },
                new Flashcard { English = "book", Polish = "książka" },
                new Flashcard { English = "bike", Polish = "rower" }
            };

            BindingContext = this; 
            InitializeComponent();
        }

        private void OnShowTranslationClicked(object? sender, EventArgs e)
        {
            if (FlashcardsCarousel.CurrentItem is Flashcard currentCard)
            {
                TranslationLabel.Text = currentCard.Polish;
            }
        }

        private void OnCurrentItemChanged(object? sender, CurrentItemChangedEventArgs e)
        {
            TranslationLabel.Text = string.Empty;
        }

        private void OnStartOverClicked(object? sender, EventArgs e)
        {
            if (Flashcards.Count > 0)
            {
                FlashcardsCarousel.Position = 0;
                TranslationLabel.Text = string.Empty;
            }
        }
    }
}