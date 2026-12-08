/*
1. Pakowanie przesyłek

Pracownik ma spakować 20 przesyłek. Dodaj Stepper pozwalający ustawić liczbę przygotowanych przesyłek od 0 do 20, Label pokazujący tę liczbę oraz ProgressBar przedstawiający wykonanie planu.

Użyj konwertera do przeliczenia liczby przesyłek na wartość postępu od 0 do 1. Dla 0 przesyłek pasek powinien być pusty, dla 10 wypełniony do połowy, a dla 20 całkowicie. Początkowo ustaw 0.

2. Formularz zgłoszenia usterki

Dodaj Editor do wpisania opisu usterki oraz Button z napisem „Wyślij zgłoszenie”.

Za pomocą konwertera steruj właściwością IsEnabled przycisku. Przycisk ma być dostępny wyłącznie wtedy, gdy opis zawiera przynajmniej jeden znak inny niż biały znak. Pusty tekst i same spacje mają blokować przycisk. Dostępność przycisku ma zmieniać się podczas pisania.

Obsługa wysyłania zgłoszenia nie jest wymagana.

3. Wybór adresu dostawy

Wyświetl przykładowy zapisany adres dostawy w Label. Dodaj zaznaczony początkowo CheckBox z opisem „Użyj zapisanego adresu” oraz Editor do wpisania innego adresu.

Edytor ma być widoczny wyłącznie po odznaczeniu pola wyboru. Wykorzystaj konwerter do powiązania zaznaczenia pola z właściwością IsVisible edytora. Konwerter ma jedynie przekształcać wartość logiczną, bez przepisywania lub zapisywania adresu.

4. Dostosowanie wielkości tekstu

Przygotuj podgląd tekstu z możliwością powiększania. Dodaj Slider ustawiający powiększenie od 50% do 200% oraz Label z przykładowym tekstem.

Konwerter ma przeliczać procent powiększenia na właściwość FontSize. Rozmiar czcionki ma zmieniać się proporcjonalnie: przy 100% wynosi 20, przy 50% — 10, a przy 200% — 40. Początkowo ustaw 100%.

7. Priorytet zgłoszenia


Dodaj Picker z priorytetami zgłoszenia: „Zwykły”, „Ważny” i „Pilny”. Obok umieść BoxView będący kolorowym oznaczeniem wybranego priorytetu.

Konwerter ma zamieniać wybraną nazwę na kolor: szary dla zwykłego zgłoszenia, pomarańczowy dla ważnego i czerwony dla pilnego. Początkowo wybierz „Zwykły”.

9. Dostępność książek w bibliotece

Wyświetl w CollectionView trzy przykładowe książki. Każda książka ma mieć właściwość z tytułem oraz właściwość logiczną informującą o jej dostępności.

W szablonie elementu wyświetl tytuł i komunikat „Dostępna” albo „Wypożyczona”. Komunikat uzyskaj przez konwerter wartości logicznej na tekst. Przygotuj dane tak, aby na liście występowały oba stany.

*/

using System.Globalization;

namespace MauiApp1;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        BooksCollectionView.ItemsSource = new List<Book>
        {
            new Book { Title = "Wiedźmin: Ostatnie życzenie", IsAvailable = true },
            new Book { Title = "Lalka", IsAvailable = false },
            new Book { Title = "Solaris", IsAvailable = true }
        };
    }
}

public class Book
{
    public string Title { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
}

public class ProgressConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is double count ? count / 20.0 : 0.0;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class IsNotWhiteSpaceConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => !string.IsNullOrWhiteSpace(value as string);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class InverseBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool isChecked ? !isChecked : false;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class ZoomToFontSizeConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is double percent ? 20.0 * (percent / 100.0) : 20.0;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class PriorityToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => (value as string) switch
        {
            "Ważny" => Colors.Orange,
            "Pilny" => Colors.Red,
            _ => Colors.Gray
        };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class AvailabilityToTextConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool isAvailable && isAvailable ? "Dostępna" : "Wypożyczona";

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
