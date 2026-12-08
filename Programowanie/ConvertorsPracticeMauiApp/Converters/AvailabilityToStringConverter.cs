using System.Globalization;

namespace ConvertersPracticeMauiApp.Converters
{
    public class AvailabilityToStringConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isAvailable)
            {
                return isAvailable ? "Dostępna" : "Wypożyczona";
            }
            return "Nieznany";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}