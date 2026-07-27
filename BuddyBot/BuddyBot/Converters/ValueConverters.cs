using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace BuddyBot.Converters;

public class BoolToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        bool hasError = value is bool b && b;
        return hasError ? Color.FromArgb("#FF4D4D") : Color.FromArgb("#203D60");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => false;
}

public class InverseBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is bool b && !b;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is bool b && !b;
    }
}

public class CategoryToBgConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string currentSelected = value?.ToString() ?? "All";
        string targetCategory = parameter?.ToString() ?? "All";

        if (currentSelected.Equals(targetCategory, StringComparison.OrdinalIgnoreCase))
        {
            return Color.FromArgb("#00E5FF"); // Active Cyan background
        }
        return Color.FromArgb("#152A42"); // Inactive Navy Card background
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => null!;
}

public class CategoryToFgConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string currentSelected = value?.ToString() ?? "All";
        string targetCategory = parameter?.ToString() ?? "All";

        if (currentSelected.Equals(targetCategory, StringComparison.OrdinalIgnoreCase))
        {
            return Color.FromArgb("#081424"); // Dark text for active cyan tab
        }
        return Color.FromArgb("#94A3B8"); // Muted text for inactive tab
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => null!;
}
