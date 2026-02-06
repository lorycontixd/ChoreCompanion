using ChoreCompanion.Models;
using ChoreCompanion.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ChoreCompanion.ViewModels;

public class MainPageViewModel : BaseViewModel
{
    private readonly ChoreService _choreService;
    private readonly TemplateService _templateService;

    // Panel visibility
    private bool _isDeleteMode;
    private bool _isCreatePanelVisible;
    private bool _isSettingsPanelVisible;
    private bool _isTemplatePanelVisible;
    private bool _isEditPanelVisible;
    private bool _isCalendarPanelVisible;

    // Create form fields
    private string _newChoreName = string.Empty;
    private DateTime _newChoreDate = DateTime.Today;
    private TimeSpan _newChoreTime = DateTime.Now.TimeOfDay;
    private bool _isRecurring;
    private int _recurringDays = 7;
    private string _newChoreCategory = "General";
    private ChorePriority _newChorePriority = ChorePriority.Medium;
    private string _newChoreDurationMinutes = string.Empty;
    private string _newChoreNotes = string.Empty;
    private bool _newChoreNotificationEnabled;
    private int _selectedReminderTimeIndex = 2; // 15 min default
    private bool _saveAsTemplate;
    private bool _isUsingTemplate;

    // Edit fields
    private ChoreItem? _editingChore;
    private string _editChoreName = string.Empty;
    private DateTime _editChoreDate = DateTime.Today;
    private TimeSpan _editChoreTime = DateTime.Now.TimeOfDay;
    private bool _editIsRecurring;
    private int _editRecurringDays = 7;
    private string _editChoreCategory = "General";
    private ChorePriority _editChorePriority = ChorePriority.Medium;
    private string _editChoreDurationMinutes = string.Empty;
    private string _editChoreNotes = string.Empty;
    private bool _editChoreNotificationEnabled;
    private int _editSelectedReminderTimeIndex = 2;

    // Calendar
    private DateTime _calendarMonth;
    private string _calendarMonthLabel = string.Empty;

    // Dropdowns
    public ObservableCollection<string> Categories { get; } = new(["General", "Kitchen", "Bathroom", "Bedroom", "Laundry", "Outdoor", "Shopping"]);
    public ObservableCollection<ChorePriority> Priorities { get; } = new(Enum.GetValues(typeof(ChorePriority)).Cast<ChorePriority>());
    public ObservableCollection<string> ReminderTimeOptions { get; } = new(["At due time", "5 min before", "15 min before", "30 min before", "1 hour before", "2 hours before", "1 day before"]);

    // Templates
    public ObservableCollection<ChoreTemplate> ChoreTemplates { get; } = new();

    // Calendar days
    public ObservableCollection<CalendarDay> CalendarDays { get; } = new();

    public MainPageViewModel()
    {
        _choreService = new ChoreService();
        _templateService = new TemplateService();
        Chores = new ObservableCollection<ChoreItem>();
        Chores.CollectionChanged += (s, e) => OnPropertyChanged(nameof(HasChores));

        IsCreatePanelVisible = false;
        IsSettingsPanelVisible = false;
        IsDeleteMode = false;
        IsTemplatePanelVisible = false;
        IsEditPanelVisible = false;
        IsCalendarPanelVisible = false;

        _calendarMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        // Commands
        CreateItemCommand = new Command(ShowCreatePanel);
        SettingsCommand = new Command(ShowSettingsPanel);
        ToggleDeleteModeCommand = new Command(ToggleDeleteMode);
        DeleteChoreCommand = new Command<ChoreItem>(async (chore) => await DeleteChoreAsync(chore));
        SaveChoreCommand = new Command(async () => await SaveNewChoreAsync());
        CancelCreateCommand = new Command(HideCreatePanel);
        CloseSettingsCommand = new Command(HideSettingsPanel);
        ShowTemplatesCommand = new Command(async () => await ShowTemplatePanelAsync());
        CloseTemplatesCommand = new Command(HideTemplatePanel);
        UseTemplateCommand = new Command<ChoreTemplate>(ApplyTemplate);
        DeleteTemplateCommand = new Command<ChoreTemplate>(async (t) => await DeleteTemplateAsync(t));

        // Edit commands
        TapChoreCommand = new Command<ChoreItem>(OnChoreTapped);
        SaveEditCommand = new Command(async () => await SaveEditAsync());
        CancelEditCommand = new Command(HideEditPanel);

        // Calendar commands
        ShowCalendarCommand = new Command(ShowCalendarPanel);
        CloseCalendarCommand = new Command(HideCalendarPanel);
        PreviousMonthCommand = new Command(GoToPreviousMonth);
        NextMonthCommand = new Command(GoToNextMonth);
    }

    // ─── Observable collections & computed ───────────────────────────
    public ObservableCollection<ChoreItem> Chores { get; }
    public bool HasChores => Chores.Count > 0;
    public DateTime MinimumChoreDate => DateTime.Today;

    // ─── Panel visibility ────────────────────────────────────────────
    public bool IsDeleteMode { get => _isDeleteMode; set => SetProperty(ref _isDeleteMode, value); }
    public bool IsCreatePanelVisible { get => _isCreatePanelVisible; set => SetProperty(ref _isCreatePanelVisible, value); }
    public bool IsSettingsPanelVisible { get => _isSettingsPanelVisible; set => SetProperty(ref _isSettingsPanelVisible, value); }
    public bool IsTemplatePanelVisible { get => _isTemplatePanelVisible; set => SetProperty(ref _isTemplatePanelVisible, value); }
    public bool IsEditPanelVisible { get => _isEditPanelVisible; set => SetProperty(ref _isEditPanelVisible, value); }
    public bool IsCalendarPanelVisible { get => _isCalendarPanelVisible; set => SetProperty(ref _isCalendarPanelVisible, value); }

    // ─── Create form properties ──────────────────────────────────────
    public string NewChoreName { get => _newChoreName; set => SetProperty(ref _newChoreName, value); }
    public DateTime NewChoreDate { get => _newChoreDate; set => SetProperty(ref _newChoreDate, value); }
    public TimeSpan NewChoreTime { get => _newChoreTime; set => SetProperty(ref _newChoreTime, value); }
    public bool IsRecurring { get => _isRecurring; set => SetProperty(ref _isRecurring, value); }
    public int RecurringDays { get => _recurringDays; set => SetProperty(ref _recurringDays, value); }
    public string NewChoreCategory { get => _newChoreCategory; set => SetProperty(ref _newChoreCategory, value); }
    public ChorePriority NewChorePriority { get => _newChorePriority; set => SetProperty(ref _newChorePriority, value); }
    public string NewChoreDurationMinutes { get => _newChoreDurationMinutes; set => SetProperty(ref _newChoreDurationMinutes, value); }
    public string NewChoreNotes { get => _newChoreNotes; set => SetProperty(ref _newChoreNotes, value); }
    public bool NewChoreNotificationEnabled { get => _newChoreNotificationEnabled; set => SetProperty(ref _newChoreNotificationEnabled, value); }
    public int SelectedReminderTimeIndex { get => _selectedReminderTimeIndex; set => SetProperty(ref _selectedReminderTimeIndex, value); }
    public bool SaveAsTemplate { get => _saveAsTemplate; set => SetProperty(ref _saveAsTemplate, value); }
    public bool IsNotUsingTemplate => !_isUsingTemplate;

    // ─── Edit form properties ────────────────────────────────────────
    public ChoreItem? EditingChore { get => _editingChore; set => SetProperty(ref _editingChore, value); }
    public string EditChoreName { get => _editChoreName; set => SetProperty(ref _editChoreName, value); }
    public DateTime EditChoreDate { get => _editChoreDate; set => SetProperty(ref _editChoreDate, value); }
    public TimeSpan EditChoreTime { get => _editChoreTime; set => SetProperty(ref _editChoreTime, value); }
    public bool EditIsRecurring { get => _editIsRecurring; set => SetProperty(ref _editIsRecurring, value); }
    public int EditRecurringDays { get => _editRecurringDays; set => SetProperty(ref _editRecurringDays, value); }
    public string EditChoreCategory { get => _editChoreCategory; set => SetProperty(ref _editChoreCategory, value); }
    public ChorePriority EditChorePriority { get => _editChorePriority; set => SetProperty(ref _editChorePriority, value); }
    public string EditChoreDurationMinutes { get => _editChoreDurationMinutes; set => SetProperty(ref _editChoreDurationMinutes, value); }
    public string EditChoreNotes { get => _editChoreNotes; set => SetProperty(ref _editChoreNotes, value); }
    public bool EditChoreNotificationEnabled { get => _editChoreNotificationEnabled; set => SetProperty(ref _editChoreNotificationEnabled, value); }
    public int EditSelectedReminderTimeIndex { get => _editSelectedReminderTimeIndex; set => SetProperty(ref _editSelectedReminderTimeIndex, value); }

    // ─── Calendar properties ─────────────────────────────────────────
    public string CalendarMonthLabel { get => _calendarMonthLabel; set => SetProperty(ref _calendarMonthLabel, value); }

    // ─── Commands ────────────────────────────────────────────────────
    public ICommand CreateItemCommand { get; }
    public ICommand SettingsCommand { get; }
    public ICommand ToggleDeleteModeCommand { get; }
    public ICommand DeleteChoreCommand { get; }
    public ICommand SaveChoreCommand { get; }
    public ICommand CancelCreateCommand { get; }
    public ICommand CloseSettingsCommand { get; }
    public ICommand ShowTemplatesCommand { get; }
    public ICommand CloseTemplatesCommand { get; }
    public ICommand UseTemplateCommand { get; }
    public ICommand DeleteTemplateCommand { get; }
    public ICommand TapChoreCommand { get; }
    public ICommand SaveEditCommand { get; }
    public ICommand CancelEditCommand { get; }
    public ICommand ShowCalendarCommand { get; }
    public ICommand CloseCalendarCommand { get; }
    public ICommand PreviousMonthCommand { get; }
    public ICommand NextMonthCommand { get; }

    // ─── Initialization ──────────────────────────────────────────────
    public async Task InitializeAsync()
    {
        await LoadChoresAsync();
    }

    public async Task LoadChoresAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            var chores = await _choreService.LoadChoresAsync();
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Chores.Clear();
                foreach (var chore in chores.OrderBy(c => c.DueDateTime))
                    Chores.Add(chore);
                OnPropertyChanged(nameof(HasChores));
            });
        }
        finally { IsBusy = false; }
    }

    // ─── Create panel ────────────────────────────────────────────────
    private void ShowCreatePanel()
    {
        _isUsingTemplate = false;
        OnPropertyChanged(nameof(IsNotUsingTemplate));

        NewChoreName = string.Empty;
        NewChoreDate = DateTime.Today;
        NewChoreTime = DateTime.Now.TimeOfDay;
        IsRecurring = false;
        RecurringDays = 7;
        NewChoreCategory = Categories.First();
        NewChorePriority = ChorePriority.Medium;
        NewChoreDurationMinutes = string.Empty;
        NewChoreNotes = string.Empty;
        NewChoreNotificationEnabled = false;
        SelectedReminderTimeIndex = 2;
        SaveAsTemplate = false;

        IsCreatePanelVisible = true;
    }

    private void HideCreatePanel() => IsCreatePanelVisible = false;

    private async Task SaveNewChoreAsync()
    {
        if (string.IsNullOrWhiteSpace(NewChoreName)) return;

        int.TryParse(NewChoreDurationMinutes, out var durationMins);

        var newChore = new ChoreItem
        {
            Name = NewChoreName.Trim(),
            DueDateTime = NewChoreDate.Date.Add(NewChoreTime),
            IsRecurring = IsRecurring,
            RecurringInterval = IsRecurring ? TimeSpan.FromDays(RecurringDays) : null,
            Category = NewChoreCategory,
            Priority = NewChorePriority,
            EstimatedDuration = durationMins > 0 ? TimeSpan.FromMinutes(durationMins) : null,
            Notes = NewChoreNotes?.Trim() ?? string.Empty,
            NotificationEnabled = NewChoreNotificationEnabled,
            ReminderMinutesBefore = GetReminderMinutes(SelectedReminderTimeIndex)
        };

        var choresList = Chores.ToList();
        await _choreService.AddChoreAsync(newChore, choresList);

        // Insert in sorted order
        var insertIndex = Chores.Count;
        for (int i = 0; i < Chores.Count; i++)
        {
            if (newChore.DueDateTime < Chores[i].DueDateTime)
            {
                insertIndex = i;
                break;
            }
        }
        Chores.Insert(insertIndex, newChore);

        // Save as template if toggled
        if (SaveAsTemplate && !_isUsingTemplate)
        {
            var template = new ChoreTemplate
            {
                Name = newChore.Name,
                Category = newChore.Category,
                Priority = newChore.Priority,
                EstimatedDuration = newChore.EstimatedDuration,
                Notes = newChore.Notes,
                IsRecurring = newChore.IsRecurring,
                RecurringDays = newChore.IsRecurring && newChore.RecurringInterval.HasValue
                    ? (int)newChore.RecurringInterval.Value.TotalDays : 7,
                NotificationEnabled = newChore.NotificationEnabled,
                ReminderMinutesBefore = newChore.ReminderMinutesBefore,
                IsDefault = false
            };
            var allTemplates = await _templateService.LoadTemplatesAsync();
            await _templateService.AddTemplateAsync(template, allTemplates);
        }

        HideCreatePanel();
    }

    // ─── Templates ───────────────────────────────────────────────────
    private async Task ShowTemplatePanelAsync()
    {
        var templates = await _templateService.LoadTemplatesAsync();
        ChoreTemplates.Clear();
        foreach (var t in templates)
            ChoreTemplates.Add(t);

        IsTemplatePanelVisible = true;
    }

    private void HideTemplatePanel() => IsTemplatePanelVisible = false;

    private void ApplyTemplate(ChoreTemplate? template)
    {
        if (template == null) return;

        _isUsingTemplate = true;
        OnPropertyChanged(nameof(IsNotUsingTemplate));

        NewChoreName = template.Name;
        NewChoreCategory = Categories.Contains(template.Category) ? template.Category : Categories.First();
        NewChorePriority = template.Priority;
        NewChoreDate = DateTime.Today;
        NewChoreTime = DateTime.Now.TimeOfDay;
        IsRecurring = template.IsRecurring;
        RecurringDays = template.RecurringDays > 0 ? template.RecurringDays : 7;
        NewChoreDurationMinutes = template.EstimatedDuration.HasValue
            ? ((int)template.EstimatedDuration.Value.TotalMinutes).ToString()
            : string.Empty;
        NewChoreNotes = template.Notes ?? string.Empty;
        NewChoreNotificationEnabled = template.NotificationEnabled;
        SelectedReminderTimeIndex = GetReminderIndex(template.ReminderMinutesBefore);
        SaveAsTemplate = false;

        IsTemplatePanelVisible = false;
        IsCreatePanelVisible = true;
    }

    private async Task DeleteTemplateAsync(ChoreTemplate? template)
    {
        if (template == null || template.IsDefault) return;

        var allTemplates = ChoreTemplates.ToList();
        await _templateService.DeleteTemplateAsync(template, allTemplates);
        ChoreTemplates.Remove(template);
    }

    // ─── Edit panel ──────────────────────────────────────────────────
    private void OnChoreTapped(ChoreItem? chore)
    {
        if (chore == null || IsDeleteMode) return;

        EditingChore = chore;
        EditChoreName = chore.Name;
        EditChoreDate = chore.DueDateTime.Date;
        EditChoreTime = chore.DueDateTime.TimeOfDay;
        EditIsRecurring = chore.IsRecurring;
        EditRecurringDays = chore.RecurringInterval.HasValue ? (int)chore.RecurringInterval.Value.TotalDays : 7;
        EditChoreCategory = Categories.Contains(chore.Category) ? chore.Category : Categories.First();
        EditChorePriority = chore.Priority;
        EditChoreDurationMinutes = chore.HasDuration ? ((int)chore.EstimatedDuration!.Value.TotalMinutes).ToString() : string.Empty;
        EditChoreNotes = chore.Notes ?? string.Empty;
        EditChoreNotificationEnabled = chore.NotificationEnabled;
        EditSelectedReminderTimeIndex = GetReminderIndex(chore.ReminderMinutesBefore);

        IsEditPanelVisible = true;
    }

    private void HideEditPanel()
    {
        IsEditPanelVisible = false;
        EditingChore = null;
    }

    private async Task SaveEditAsync()
    {
        if (EditingChore == null || string.IsNullOrWhiteSpace(EditChoreName)) return;

        int.TryParse(EditChoreDurationMinutes, out var durationMins);

        EditingChore.Name = EditChoreName.Trim();
        EditingChore.DueDateTime = EditChoreDate.Date.Add(EditChoreTime);
        EditingChore.IsRecurring = EditIsRecurring;
        EditingChore.RecurringInterval = EditIsRecurring ? TimeSpan.FromDays(EditRecurringDays) : null;
        EditingChore.Category = EditChoreCategory;
        EditingChore.Priority = EditChorePriority;
        EditingChore.EstimatedDuration = durationMins > 0 ? TimeSpan.FromMinutes(durationMins) : null;
        EditingChore.Notes = EditChoreNotes?.Trim() ?? string.Empty;
        EditingChore.NotificationEnabled = EditChoreNotificationEnabled;
        EditingChore.ReminderMinutesBefore = GetReminderMinutes(EditSelectedReminderTimeIndex);
        EditingChore.UpdateOverdueStatus();

        // Re-sort: remove and re-insert
        var chore = EditingChore;
        Chores.Remove(chore);
        var insertIndex = Chores.Count;
        for (int i = 0; i < Chores.Count; i++)
        {
            if (chore.DueDateTime < Chores[i].DueDateTime)
            {
                insertIndex = i;
                break;
            }
        }
        Chores.Insert(insertIndex, chore);

        await _choreService.SaveAllChoresAsync(Chores.ToList());

        HideEditPanel();
    }

    // ─── Delete ──────────────────────────────────────────────────────
    private async Task DeleteChoreAsync(ChoreItem? chore)
    {
        if (chore == null || !IsDeleteMode) return;

        var choresList = Chores.ToList();
        await _choreService.DeleteChoreAsync(chore, choresList);
        Chores.Remove(chore);
    }

    private void ToggleDeleteMode() => IsDeleteMode = !IsDeleteMode;

    // ─── Settings ────────────────────────────────────────────────────
    private void ShowSettingsPanel() => IsSettingsPanelVisible = true;
    private void HideSettingsPanel() => IsSettingsPanelVisible = false;

    // ─── Calendar ────────────────────────────────────────────────────
    private void ShowCalendarPanel()
    {
        _calendarMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        BuildCalendarDays();
        IsCalendarPanelVisible = true;
    }

    private void HideCalendarPanel() => IsCalendarPanelVisible = false;

    private void GoToPreviousMonth()
    {
        _calendarMonth = _calendarMonth.AddMonths(-1);
        BuildCalendarDays();
    }

    private void GoToNextMonth()
    {
        _calendarMonth = _calendarMonth.AddMonths(1);
        BuildCalendarDays();
    }

    private void BuildCalendarDays()
    {
        CalendarMonthLabel = _calendarMonth.ToString("MMMM yyyy");
        CalendarDays.Clear();

        var firstDay = _calendarMonth;
        var daysInMonth = DateTime.DaysInMonth(firstDay.Year, firstDay.Month);
        // Monday = 0, so shift accordingly
        var startDow = ((int)firstDay.DayOfWeek + 6) % 7; // Mon=0

        // Collect chore dates for this month
        var choreDates = new Dictionary<int, List<ChoreItem>>();
        foreach (var chore in Chores)
        {
            if (chore.DueDateTime.Year == firstDay.Year && chore.DueDateTime.Month == firstDay.Month)
            {
                var day = chore.DueDateTime.Day;
                if (!choreDates.ContainsKey(day))
                    choreDates[day] = new List<ChoreItem>();
                choreDates[day].Add(chore);
            }
        }

        // Empty cells before first day
        for (int i = 0; i < startDow; i++)
            CalendarDays.Add(new CalendarDay { DayNumber = 0, IsEmpty = true });

        // Day cells
        for (int d = 1; d <= daysInMonth; d++)
        {
            var hasChores = choreDates.ContainsKey(d);
            var choreCount = hasChores ? choreDates[d].Count : 0;
            var isToday = d == DateTime.Today.Day && firstDay.Month == DateTime.Today.Month && firstDay.Year == DateTime.Today.Year;

            CalendarDays.Add(new CalendarDay
            {
                DayNumber = d,
                IsToday = isToday,
                HasChores = hasChores,
                ChoreCount = choreCount,
                IsEmpty = false
            });
        }
    }

    // ─── Helpers ─────────────────────────────────────────────────────
    public void RefreshOverdueStatus()
    {
        foreach (var chore in Chores)
            chore.UpdateOverdueStatus();
    }

    private static int GetReminderMinutes(int index) => index switch
    {
        0 => 0,
        1 => 5,
        2 => 15,
        3 => 30,
        4 => 60,
        5 => 120,
        6 => 1440,
        _ => 15
    };

    private static int GetReminderIndex(int minutes) => minutes switch
    {
        0 => 0,
        5 => 1,
        15 => 2,
        30 => 3,
        60 => 4,
        120 => 5,
        1440 => 6,
        _ => 2
    };
}

// Simple model for calendar display
public class CalendarDay
{
    public int DayNumber { get; set; }
    public bool IsToday { get; set; }
    public bool HasChores { get; set; }
    public int ChoreCount { get; set; }
    public bool IsEmpty { get; set; }
    public string DayText => IsEmpty ? "" : DayNumber.ToString();
}
