namespace ChoreCompanion.Models;

public class ChoreTemplate
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public ChorePriority Priority { get; set; } = ChorePriority.Medium;
    public TimeSpan? EstimatedDuration { get; set; }
    public string Notes { get; set; } = string.Empty;
    public bool IsRecurring { get; set; }
    public int RecurringDays { get; set; } = 7;
    public bool IsDefault { get; set; }
    public bool NotificationEnabled { get; set; }
    public int ReminderMinutesBefore { get; set; } = 15;
}
