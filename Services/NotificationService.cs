using ChoreCompanion.Models;

namespace ChoreCompanion.Services;

public class NotificationService
{
    private readonly List<ChoreNotification> _scheduledNotifications = new();
    private Timer? _checkTimer;
    private bool _isRunning;

    public void StartMonitoring()
    {
        if (_isRunning)
            return;

        _isRunning = true;
        // Delay the first check to ensure the app is fully loaded
        _checkTimer = new Timer(CheckForDueChores, null, TimeSpan.FromSeconds(5), TimeSpan.FromMinutes(1));
    }

    public void StopMonitoring()
    {
        _isRunning = false;
        _checkTimer?.Dispose();
        _checkTimer = null;
    }

    public void ScheduleNotification(ChoreItem chore, TimeSpan reminderOffset)
    {
        // Remove any existing notification for this chore
        CancelNotification(chore.Id);

        var notifyTime = chore.DueDateTime.Subtract(reminderOffset);

        // Don't schedule if the notify time is in the past
        if (notifyTime <= DateTime.Now)
            return;

        var notification = new ChoreNotification
        {
            ChoreId = chore.Id,
            ChoreName = chore.Name,
            DueDateTime = chore.DueDateTime,
            NotifyDateTime = notifyTime,
            IsTriggered = false
        };

        _scheduledNotifications.Add(notification);
        System.Diagnostics.Debug.WriteLine($"Notification scheduled for '{chore.Name}' at {notifyTime}");
    }

    public void ScheduleNotificationAtDueTime(ChoreItem chore)
    {
        ScheduleNotification(chore, TimeSpan.Zero);
    }

    public void CancelNotification(string choreId)
    {
        _scheduledNotifications.RemoveAll(n => n.ChoreId == choreId);
    }

    public void CancelAllNotifications()
    {
        _scheduledNotifications.Clear();
    }

    private void CheckForDueChores(object? state)
    {
        try
        {
            // Don't process if app is not ready
            if (Application.Current == null)
                return;

            var now = DateTime.Now;
            var dueNotifications = _scheduledNotifications
                .Where(n => !n.IsTriggered && n.NotifyDateTime <= now)
                .ToList();

            foreach (var notification in dueNotifications)
            {
                notification.IsTriggered = true;

                // Show notification on main thread
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await ShowNotificationAsync(notification);
                });
            }

            // Clean up triggered notifications
            _scheduledNotifications.RemoveAll(n => n.IsTriggered);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error checking for due chores: {ex.Message}");
        }
    }

    private async Task ShowNotificationAsync(ChoreNotification notification)
    {
        try
        {
            // Ensure app and windows are available
            if (Application.Current?.Windows == null || !Application.Current.Windows.Any())
                return;

            var currentPage = Application.Current.Windows.FirstOrDefault()?.Page;
            if (currentPage == null)
                return;

            var timeUntilDue = notification.DueDateTime - DateTime.Now;
            string message;

            if (timeUntilDue <= TimeSpan.Zero)
            {
                message = $"'{notification.ChoreName}' is now due!";
            }
            else if (timeUntilDue.TotalMinutes < 60)
            {
                message = $"'{notification.ChoreName}' is due in {(int)timeUntilDue.TotalMinutes} minutes!";
            }
            else
            {
                message = $"'{notification.ChoreName}' is due in {(int)timeUntilDue.TotalHours} hours!";
            }

            await currentPage.DisplayAlert(
                "⏰ Chore Reminder",
                message,
                "OK");

            // Play notification sound if available
            PlayNotificationSound();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error showing notification: {ex.Message}");
        }
    }

    private void PlayNotificationSound()
    {
        try
        {
            // Vibrate the device if supported
#if ANDROID || IOS
            if (Vibration.Default.IsSupported)
            {
                Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(500));
            }
#endif
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error playing notification sound: {ex.Message}");
        }
    }

    public List<ChoreNotification> GetScheduledNotifications()
    {
        return _scheduledNotifications.ToList();
    }
}

public class ChoreNotification
{
    public string ChoreId { get; set; } = string.Empty;
    public string ChoreName { get; set; } = string.Empty;
    public DateTime DueDateTime { get; set; }
    public DateTime NotifyDateTime { get; set; }
    public bool IsTriggered { get; set; }
}