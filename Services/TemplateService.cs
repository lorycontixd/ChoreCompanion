using ChoreCompanion.Models;
using System.Text.Json;

namespace ChoreCompanion.Services;

public class TemplateService
{
    private const string TemplatesFileName = "templates.json";
    private readonly string _filePath;

    public TemplateService()
    {
        _filePath = Path.Combine(FileSystem.AppDataDirectory, TemplatesFileName);
    }

    public static List<ChoreTemplate> GetDefaultTemplates()
    {
        return new List<ChoreTemplate>
        {
            new ChoreTemplate
            {
                Id = "default-weekly-laundry",
                Name = "Weekly Laundry",
                Category = "Laundry",
                Priority = ChorePriority.Medium,
                EstimatedDuration = TimeSpan.FromMinutes(90),
                Notes = "Separate colors from whites. Use cold water for darks.",
                IsRecurring = true,
                RecurringDays = 7,
                IsDefault = true
            },
            new ChoreTemplate
            {
                Id = "default-deep-clean-kitchen",
                Name = "Deep Clean Kitchen",
                Category = "Kitchen",
                Priority = ChorePriority.High,
                EstimatedDuration = TimeSpan.FromMinutes(120),
                Notes = "Clean oven, defrost freezer, wipe cabinets, clean behind appliances.",
                IsRecurring = true,
                RecurringDays = 30,
                IsDefault = true
            },
            new ChoreTemplate
            {
                Id = "default-bathroom-clean",
                Name = "Bathroom Cleaning",
                Category = "Bathroom",
                Priority = ChorePriority.Medium,
                EstimatedDuration = TimeSpan.FromMinutes(45),
                Notes = "Clean toilet, sink, mirror, and shower. Mop floor.",
                IsRecurring = true,
                RecurringDays = 7,
                IsDefault = true
            },
            new ChoreTemplate
            {
                Id = "default-change-bedsheets",
                Name = "Change Bed Sheets",
                Category = "Bedroom",
                Priority = ChorePriority.Low,
                EstimatedDuration = TimeSpan.FromMinutes(20),
                Notes = "Strip bed, wash sheets, make bed with fresh linens.",
                IsRecurring = true,
                RecurringDays = 14,
                IsDefault = true
            }
        };
    }

    public async Task<List<ChoreTemplate>> LoadTemplatesAsync()
    {
        try
        {
            var templates = new List<ChoreTemplate>();
            templates.AddRange(GetDefaultTemplates());

            if (File.Exists(_filePath))
            {
                var json = await File.ReadAllTextAsync(_filePath);
                var customTemplates = JsonSerializer.Deserialize<List<ChoreTemplate>>(json) ?? new List<ChoreTemplate>();
                templates.AddRange(customTemplates);
            }

            return templates;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading templates: {ex.Message}");
            return GetDefaultTemplates();
        }
    }

    public async Task SaveCustomTemplatesAsync(IEnumerable<ChoreTemplate> allTemplates)
    {
        try
        {
            var customTemplates = allTemplates.Where(t => !t.IsDefault).ToList();
            var json = JsonSerializer.Serialize(customTemplates, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(_filePath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving templates: {ex.Message}");
        }
    }

    public async Task AddTemplateAsync(ChoreTemplate template, List<ChoreTemplate> currentTemplates)
    {
        template.IsDefault = false;
        currentTemplates.Add(template);
        await SaveCustomTemplatesAsync(currentTemplates);
    }

    public async Task DeleteTemplateAsync(ChoreTemplate template, List<ChoreTemplate> currentTemplates)
    {
        if (template.IsDefault) return;
        currentTemplates.Remove(template);
        await SaveCustomTemplatesAsync(currentTemplates);
    }
}
