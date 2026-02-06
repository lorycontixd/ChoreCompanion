using System.Globalization;
using ChoreCompanion.Models;

namespace ChoreCompanion.Converters;

public class PriorityToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is ChorePriority priority)
        {
            return priority switch
            {
                ChorePriority.Low => Colors.Green,
                ChorePriority.Medium => Colors.Orange,
                ChorePriority.High => Colors.Red,
                _ => Colors.Gray
            };
        }
        return Colors.Gray;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
