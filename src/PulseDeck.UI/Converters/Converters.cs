// ============================================================================
// PulseDeck - Value Converters
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: WPF value converters for XAML bindings
// ============================================================================

using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace PulseDeck.UI.Converters;

/// <summary>
/// Converts a boolean value to an opacity value
/// True = 1.0 (fully visible), False = 0.5 (dimmed)
/// </summary>
public class BoolToOpacityConverter : IValueConverter
{
    /// <summary>
    /// The opacity to use when value is true
    /// </summary>
    public double TrueOpacity { get; set; } = 1.0;

    /// <summary>
    /// The opacity to use when value is false
    /// </summary>
    public double FalseOpacity { get; set; } = 0.5;

    /// <summary>
    /// Converts a boolean to an opacity value
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
        {
            return boolValue ? TrueOpacity : FalseOpacity;
        }
        return FalseOpacity;
    }

    /// <summary>
    /// Converts back (not implemented)
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts a Color to a SolidColorBrush
/// </summary>
public class ColorToBrushConverter : IValueConverter
{
    /// <summary>
    /// Static singleton instance for XAML use
    /// </summary>
    public static readonly ColorToBrushConverter Instance = new();

    /// <summary>
    /// Converts a Color to a SolidColorBrush
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Color color)
        {
            return new SolidColorBrush(color);
        }
        if (value is string colorString)
        {
            try
            {
                var color2 = (Color)ColorConverter.ConvertFromString(colorString);
                return new SolidColorBrush(color2);
            }
            catch
            {
                Debug.WriteLine($"[ColorToBrushConverter] Failed to parse color: {colorString}");
            }
        }
        return Brushes.Transparent;
    }

    /// <summary>
    /// Converts back (extracts color from brush)
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is SolidColorBrush brush)
        {
            return brush.Color;
        }
        return Colors.Transparent;
    }
}

/// <summary>
/// Converts a TimeSpan to a formatted time string (mm:ss or hh:mm:ss)
/// </summary>
public class TimeSpanToStringConverter : IValueConverter
{
    /// <summary>
    /// Converts a TimeSpan to a display string
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is TimeSpan timeSpan)
        {
            if (timeSpan.TotalHours >= 1)
            {
                return timeSpan.ToString(@"h\:mm\:ss");
            }
            return timeSpan.ToString(@"m\:ss");
        }
        if (value is double seconds)
        {
            var ts = TimeSpan.FromSeconds(seconds);
            if (ts.TotalHours >= 1)
            {
                return ts.ToString(@"h\:mm\:ss");
            }
            return ts.ToString(@"m\:ss");
        }
        return "0:00";
    }

    /// <summary>
    /// Converts back (not implemented)
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Inverts a boolean value
/// </summary>
public class InverseBoolConverter : IValueConverter
{
    /// <summary>
    /// Inverts the boolean value
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
        {
            return !boolValue;
        }
        return false;
    }

    /// <summary>
    /// Inverts back
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
        {
            return !boolValue;
        }
        return false;
    }
}

/// <summary>
/// Converts a null value to a visibility
/// </summary>
public class NullToVisibilityConverter : IValueConverter
{
    /// <summary>
    /// The visibility when value is null
    /// </summary>
    public Visibility NullVisibility { get; set; } = Visibility.Collapsed;

    /// <summary>
    /// The visibility when value is not null
    /// </summary>
    public Visibility NotNullVisibility { get; set; } = Visibility.Visible;

    /// <summary>
    /// Converts a null check to a visibility
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value == null ? NullVisibility : NotNullVisibility;
    }

    /// <summary>
    /// Converts back (not implemented)
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Multiplies a value by a factor (for responsive sizing)
/// </summary>
public class MultiplyConverter : IValueConverter
{
    /// <summary>
    /// The multiplication factor
    /// </summary>
    public double Factor { get; set; } = 1.0;

    /// <summary>
    /// Multiplies the value by the factor
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double doubleValue)
        {
            var factor = Factor;
            
            // Parameter can override factor
            if (parameter is double paramFactor)
            {
                factor = paramFactor;
            }
            else if (parameter is string paramString && double.TryParse(paramString, out var parsed))
            {
                factor = parsed;
            }

            return doubleValue * factor;
        }
        return value;
    }

    /// <summary>
    /// Divides to convert back
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double doubleValue && Factor != 0)
        {
            return doubleValue / Factor;
        }
        return value;
    }
}

/// <summary>
/// Converts an enum value to a boolean (for RadioButton bindings)
/// </summary>
public class EnumToBoolConverter : IValueConverter
{
    /// <summary>
    /// Compares the enum value to the parameter
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null || parameter == null)
        {
            return false;
        }
        return value.ToString() == parameter.ToString();
    }

    /// <summary>
    /// Returns the parameter if true
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is true && parameter != null)
        {
            return Enum.Parse(targetType, parameter.ToString()!);
        }
        return Binding.DoNothing;
    }
}

/// <summary>
/// Formats file size to human-readable format
/// </summary>
public class FileSizeConverter : IValueConverter
{
    /// <summary>
    /// Converts bytes to human-readable format
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }
        return "0 B";
    }

    /// <summary>
    /// Converts back (not implemented)
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Converts slider percentage to width for progress bars
/// </summary>
public class PercentToWidthConverter : IValueConverter
{
    /// <summary>
    /// Static singleton instance for XAML use
    /// </summary>
    public static readonly PercentToWidthConverter Instance = new();

    /// <summary>
    /// Converts a percentage value to a proportional width
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // This is a placeholder - actual width calculation happens in control
        return value;
    }

    /// <summary>
    /// Converts back (not implemented)
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
