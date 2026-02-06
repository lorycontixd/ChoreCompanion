using System.Globalization;

namespace ChoreCompanion.Converters;

public class ReminderTimeToStringConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int minutes)
        {
            return minutes switch
            {
                0 => "At due time",
                5 => "5 min before",
                15 => "15 min before",
                30 => "30 min before",
                60 => "1 hour before",
                120 => "2 hours before",
                1440 => "1 day before",
                _ => $"{minutes} min before"
            };
        }
        return "15 min before";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}