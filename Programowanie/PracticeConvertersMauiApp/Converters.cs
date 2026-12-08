using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace practiceconvertersmauiapp
{
    public class ProgressConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is double count)
                return count / 20.0;
            return 0.0;
        }
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => null;
    }

    public class IsNotWhiteSpaceConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string text)
                return !string.IsNullOrWhiteSpace(text);
            return false;
        }
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => null;
    }

    public class InverseBoolConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool flag)
                return !flag;
            return true;
        }
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool flag)
                return !flag;
            return false;
        }
    }

    public class ZoomToFontSizeConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is double percent)
                return (percent / 100.0) * 20.0;
            return 20.0;
        }
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => null;
    }

    public class PriorityToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            string? priority = value as string;
            return priority switch
            {
                "Ważny" => Colors.Orange,
                "Pilny" => Colors.Red,
                _ => Colors.Gray,
            };
        }
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => null;
    }

    public class AvailabilityToTextConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isAvailable)
                return isAvailable ? "Dostępna" : "Wypożyczona";
            return "Nieznana";
        }
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => null;
    }
}