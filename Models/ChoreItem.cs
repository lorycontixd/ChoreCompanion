using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ChoreCompanion.Models;

public enum ChorePriority
{
    Low,
    Medium,
    High
}

public class ChoreItem : INotifyPropertyChanged
{
    private string _name = string.Empty;
    private DateTime _dueDateTime = DateTime.Today;
    private bool _isRecurring;
    private TimeSpan? _recurringInterval;
    private string _category = "General";
    private ChorePriority _priority = ChorePriority.Medium;
    private bool _isOverdue;
    private TimeSpan? _estimatedDuration;
    private string _notes = string.Empty;
    private bool _notificationEnabled;
    private int _reminderMinutesBefore = 15;

    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    public DateTime DueDateTime
    {
        get => _dueDateTime;
        set
        {
            _dueDateTime = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(FormattedDueDate));
            OnPropertyChanged(nameof(FormattedDueTime));
            UpdateOverdueStatus();
        }
    }

    public bool IsRecurring
    {
        get => _isRecurring;
        set { _isRecurring = value; OnPropertyChanged(); }
    }

    public TimeSpan? RecurringInterval
    {
        get => _recurringInterval;
        set { _recurringInterval = value; OnPropertyChanged(); }
    }

    public string Category
    {
        get => _category;
        set { _category = value; OnPropertyChanged(); OnPropertyChanged(nameof(HasCategory)); }
    }

    public ChorePriority Priority
    {
        get => _priority;
        set { _priority = value; OnPropertyChanged(); }
    }

    public bool IsOverdue
    {
        get => _isOverdue;
        set { _isOverdue = value; OnPropertyChanged(); }
    }

    public TimeSpan? EstimatedDuration
    {
        get => _estimatedDuration;
        set { _estimatedDuration = value; OnPropertyChanged(); OnPropertyChanged(nameof(HasDuration)); OnPropertyChanged(nameof(FormattedDuration)); }
    }

    public string Notes
    {
        get => _notes;
        set { _notes = value; OnPropertyChanged(); }
    }

    public bool NotificationEnabled
    {
        get => _notificationEnabled;
        set { _notificationEnabled = value; OnPropertyChanged(); }
    }

    public int ReminderMinutesBefore
    {
        get => _reminderMinutesBefore;
        set { _reminderMinutesBefore = value; OnPropertyChanged(); }
    }

    // Computed properties
    public bool HasCategory => !string.IsNullOrWhiteSpace(Category) && Category != "General";
    public bool HasDuration => EstimatedDuration.HasValue && EstimatedDuration.Value.TotalMinutes > 0;

    public string FormattedDueDate
    {
        get
        {
            if (DueDateTime.Date == DateTime.Today)
                return "Today";
            if (DueDateTime.Date == DateTime.Today.AddDays(1))
                return "Tomorrow";
            if (DueDateTime.Date == DateTime.Today.AddDays(-1))
                return "Yesterday";
            return DueDateTime.ToString("MMM dd");
        }
    }

    public string FormattedDueTime => DueDateTime.ToString("HH:mm");

    public string FormattedDuration
    {
        get
        {
            if (!HasDuration) return string.Empty;
            var mins = (int)EstimatedDuration!.Value.TotalMinutes;
            return mins >= 60 ? $"{mins / 60}h {mins % 60}m" : $"{mins}m";
        }
    }

    public void UpdateOverdueStatus()
    {
        IsOverdue = DueDateTime < DateTime.Now;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
