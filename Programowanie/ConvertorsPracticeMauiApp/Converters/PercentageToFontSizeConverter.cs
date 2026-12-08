using System.Globalization;

namespace ConvertersPracticeMauiApp.Converters
{
    public class PercentageToFontSizeConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is double percentage)
            {
                // 100% -> 20, więc bazowy rozmiar to 20
                return (percentage / 100.0) * 20.0;
            }
            return 20.0;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}