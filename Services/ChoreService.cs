using ChoreCompanion.Models;
using System.Text.Json;

namespace ChoreCompanion.Services;

public class ChoreService
{
    private const string ChoresFileName = "chores.json";
    private readonly string _filePath;

    public ChoreService()
    {
        _filePath = Path.Combine(FileSystem.AppDataDirectory, ChoresFileName);
    }

    public async Task<List<ChoreItem>> LoadChoresAsync()
    {
        try
        {
            if (!File.Exists(_filePath))
                return new List<ChoreItem>();

            var json = await File.ReadAllTextAsync(_filePath);
            var chores = JsonSerializer.Deserialize<List<ChoreItem>>(json) ?? new List<ChoreItem>();

            foreach (var chore in chores)
                chore.UpdateOverdueStatus();

            return chores;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading chores: {ex.Message}");
            return new List<ChoreItem>();
        }
    }

    public async Task SaveAllChoresAsync(List<ChoreItem> chores)
    {
        try
        {
            var json = JsonSerializer.Serialize(chores, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(_filePath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving chores: {ex.Message}");
        }
    }

    public async Task AddChoreAsync(ChoreItem chore, List<ChoreItem> currentChores)
    {
        currentChores.Add(chore);
        await SaveAllChoresAsync(currentChores);
    }

    public async Task DeleteChoreAsync(ChoreItem chore, List<ChoreItem> currentChores)
    {
        currentChores.Remove(chore);
        await SaveAllChoresAsync(currentChores);
    }
}
