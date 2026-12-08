using System.Globalization;

namespace ConvertersPracticeMauiApp.Converters
{
    public class PriorityToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string priority)
            {
                return priority switch
                {
                    "Ważny" => Colors.Orange,
                    "Pilny" => Colors.Red,
                    _ => Colors.Gray, // Zwykły lub domyślny
                };
            }
            return Colors.Gray;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}