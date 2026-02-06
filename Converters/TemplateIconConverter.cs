using System;
using System.Globalization;
using ChoreCompanion.Models;

namespace ChoreCompanion.Converters;

public class TemplateIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is ChoreItem chore)
        {
            if (chore.IsRecurring)
                return "??";
            if (chore.Category?.Equals("Shopping", StringComparison.OrdinalIgnoreCase) == true)
                return "??";
            if (chore.Category?.Equals("Bedroom", StringComparison.OrdinalIgnoreCase) == true)
                return "???";
            if (chore.Category?.Equals("Bathroom", StringComparison.OrdinalIgnoreCase) == true)
                return "??";
            if (chore.Category?.Equals("Outdoor", StringComparison.OrdinalIgnoreCase) == true)
                return "??";
            if (chore.Category?.Equals("General", StringComparison.OrdinalIgnoreCase) == true)
                return "??";
            if (chore.Category?.Equals("Kitchen", StringComparison.OrdinalIgnoreCase) == true)
                return "??";
            return "??";
        }
        return "??";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
