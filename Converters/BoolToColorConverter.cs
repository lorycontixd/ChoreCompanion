using System.Globalization;

namespace ChoreCompanion.Converters;

public class BoolToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isOverdue)
        {
            // Red for overdue, default text color otherwise
            return isOverdue 
                ? Color.FromArgb("#E74C3C") 
                : Application.Current?.RequestedTheme == AppTheme.Dark 
                    ? Colors.White 
                    : Colors.Black;
        }
        return Colors.Black;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class BoolToDeleteModeColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isDeleteMode)
        {
            return isDeleteMode ? Color.FromArgb("#E74C3C") : Color.FromArgb("#3498DB");
        }
        return Color.FromArgb("#3498DB");
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class InverseBoolConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
        {
            return !boolValue;
        }
        return true;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
        {
            return !boolValue;
        }
        return false;
    }
}
