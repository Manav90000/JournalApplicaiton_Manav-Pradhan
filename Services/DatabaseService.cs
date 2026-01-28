using SQLite;
using MindFlow.Models;

namespace MindFlow.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;
    private readonly string _dbPath;

    public DatabaseService()
    {
        _dbPath = Path.Combine(FileSystem.AppDataDirectory, "journal.db");
    }

    private async Task InitAsync()
    {
        if (_database != null)
            return;

        _database = new SQLiteAsyncConnection(_dbPath);
        await _database.CreateTableAsync<JournalEntry>();
        await _database.CreateTableAsync<Tag>();

        // Seed Tags if empty
        var tagCount = await _database.Table<Tag>().CountAsync();
        if (tagCount == 0)
        {
            var preBuiltTags = new List<string> { 
                "Work", "Career", "Studies", "Family", "Friends", "Relationships", "Health", "Fitness", 
                "Personal Growth", "Self-care", "Hobbies", "Travel", "Nature", "Finance", "Spirituality", 
                "Birthday", "Holiday", "Vacation", "Celebration", "Exercise", "Reading", "Writing", 
                "Cooking", "Meditation", "Yoga", "Music", "Shopping", "Parenting", "Projects", "Planning", "Reflection" 
            };
            foreach (var tagName in preBuiltTags)
            {
                await _database.InsertAsync(new Tag { Name = tagName, IsPreBuilt = true });
            }
        }
    }

    // Journal Entry Operations
    public async Task<List<JournalEntry>> GetAllEntriesAsync()
    {
        await InitAsync();
        return await _database!.Table<JournalEntry>()
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();
    }

    public async Task<JournalEntry?> GetEntryByIdAsync(int id)
    {
        await InitAsync();
        return await _database!.Table<JournalEntry>()
            .Where(e => e.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<JournalEntry?> GetEntryByDateAsync(DateTime date)
    {
        await InitAsync();
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);
        
        return await _database!.Table<JournalEntry>()
            .Where(e => e.CreatedAt >= startOfDay && e.CreatedAt < endOfDay)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveEntryAsync(JournalEntry entry)
    {
        await InitAsync();
        entry.UpdatedAt = DateTime.Now;
        
        if (entry.Id != 0)
        {
            await _database!.UpdateAsync(entry);
            return entry.Id;
        }
        else
        {
            // Set timestamp if not set
            if (entry.CreatedAt == default)
                entry.CreatedAt = DateTime.Now;
            return await _database!.InsertAsync(entry);
        }
    }

    public async Task<int> DeleteEntryAsync(JournalEntry entry)
    {
        await InitAsync();
        return await _database!.DeleteAsync(entry);
    }

    public async Task<List<JournalEntry>> SearchEntriesAsync(string searchTerm)
    {
        await InitAsync();
        searchTerm = searchTerm.ToLower();
        
        var allEntries = await _database!.Table<JournalEntry>().ToListAsync();
        return allEntries
            .Where(e => e.Title.ToLower().Contains(searchTerm) || 
                       e.Content.ToLower().Contains(searchTerm) ||
                       e.Tags.ToLower().Contains(searchTerm) ||
                       e.PrimaryMood.ToLower().Contains(searchTerm))
            .OrderByDescending(e => e.CreatedAt)
            .ToList();
    }

    public async Task<List<JournalEntry>> GetEntriesByDateRangeAsync(DateTime start, DateTime end)
    {
        await InitAsync();
        return await _database!.Table<JournalEntry>()
            .Where(e => e.CreatedAt >= start && e.CreatedAt <= end)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<JournalEntry>> GetEntriesByMoodAsync(string mood)
    {
        await InitAsync();
        var allEntries = await _database!.Table<JournalEntry>().ToListAsync();
        return allEntries
            .Where(e => e.PrimaryMood == mood || e.SecondaryMoods.Contains(mood))
            .OrderByDescending(e => e.CreatedAt)
            .ToList();
    }

    public async Task<List<JournalEntry>> GetEntriesByTagAsync(string tag)
    {
        await InitAsync();
        var allEntries = await _database!.Table<JournalEntry>().ToListAsync();
        return allEntries
            .Where(e => e.TagList.Contains(tag))
            .OrderByDescending(e => e.CreatedAt)
            .ToList();
    }

    // Tag Operations
    public async Task<List<Tag>> GetAllTagsAsync()
    {
        await InitAsync();
        return await _database!.Table<Tag>()
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<List<Tag>> GetTagsAsync() => await GetAllTagsAsync();
    public async Task<JournalEntry?> GetEntryAsync(int id) => await GetEntryByIdAsync(id);
    public async Task<List<JournalEntry>> GetEntriesAsync() => await GetAllEntriesAsync();

    public async Task<int> SaveTagAsync(Tag tag)
    {
        await InitAsync();
        if (tag.Id != 0)
        {
            await _database!.UpdateAsync(tag);
            return tag.Id;
        }
        else
        {
            return await _database!.InsertAsync(tag);
        }
    }

    public async Task<int> DeleteTagAsync(Tag tag)
    {
        await InitAsync();
        return await _database!.DeleteAsync(tag);
    }

    // Analytics
    public async Task<int> GetCurrentStreakAsync()
    {
        await InitAsync();
        var entries = await _database!.Table<JournalEntry>()
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();

        if (entries.Count == 0)
            return 0;

        var streak = 0;
        var currentDate = DateTime.Today;

        var entryDates = entries.Select(e => e.CreatedAt.Date).Distinct().ToList();

        if (entryDates.FirstOrDefault() != DateTime.Today && entryDates.FirstOrDefault() != DateTime.Today.AddDays(-1))
            return 0;

        foreach (var date in entryDates)
        {
            if (date == DateTime.Today.AddDays(-streak))
            {
                streak++;
            }
            else
            {
                break;
            }
        }

        return streak;
    }

    public async Task<int> GetLongestStreakAsync()
    {
        await InitAsync();
        var entries = await _database!.Table<JournalEntry>()
            .OrderBy(e => e.CreatedAt)
            .ToListAsync();

        if (entries.Count == 0)
            return 0;

        var longestStreak = 0;
        var currentStreak = 0;
        DateTime? previousDate = null;

        var entryDates = entries.Select(e => e.CreatedAt.Date).Distinct().OrderBy(d => d).ToList();

        foreach (var currentDate in entryDates)
        {
            if (previousDate == null || (currentDate - previousDate.Value).Days == 1)
            {
                currentStreak++;
            }
            else
            {
                currentStreak = 1;
            }
            
            longestStreak = Math.Max(longestStreak, currentStreak);
            previousDate = currentDate;
        }

        return longestStreak;
    }

    public async Task<List<DateTime>> GetMissedDaysAsync(int daysBack = 30)
    {
        await InitAsync();
        var start = DateTime.Today.AddDays(-daysBack);
        var entries = await _database!.Table<JournalEntry>()
            .Where(e => e.CreatedAt >= start)
            .ToListAsync();

        var entryDates = entries.Select(e => e.CreatedAt.Date).ToHashSet();
        var missedDays = new List<DateTime>();

        for (int i = 0; i <= daysBack; i++)
        {
            var date = start.AddDays(i);
            if (date < DateTime.Today && !entryDates.Contains(date))
            {
                missedDays.Add(date);
            }
        }

        return missedDays;
    }

    public async Task<Dictionary<string, int>> GetMoodDistributionAsync()
    {
        await InitAsync();
        var entries = await _database!.Table<JournalEntry>().ToListAsync();
        var moodCounts = new Dictionary<string, int>();

        foreach (var entry in entries)
        {
            if (!string.IsNullOrEmpty(entry.PrimaryMood))
            {
                if (moodCounts.ContainsKey(entry.PrimaryMood))
                    moodCounts[entry.PrimaryMood]++;
                else
                    moodCounts[entry.PrimaryMood] = 1;
            }
        }

        return moodCounts;
    }

    public async Task<string?> GetMostFrequentMoodAsync()
    {
        var distribution = await GetMoodDistributionAsync();
        return distribution.OrderByDescending(x => x.Value).FirstOrDefault().Key;
    }

    public async Task<Dictionary<DateTime, int>> GetWordCountTrendsAsync(int daysBack = 7)
    {
        await InitAsync();
        var start = DateTime.Today.AddDays(-daysBack);
        var entries = await _database!.Table<JournalEntry>()
            .Where(e => e.CreatedAt >= start)
            .ToListAsync();

        if (!entries.Any()) return new Dictionary<DateTime, int>();

        return entries
            .GroupBy(e => e.CreatedAt.Date)
            .ToDictionary(g => g.Key, g => (int)g.Average(e => e.WordCount));
    }

    public async Task<Dictionary<string, int>> GetTagUsageAsync()
    {
        await InitAsync();
        var entries = await _database!.Table<JournalEntry>().ToListAsync();
        var tagCounts = new Dictionary<string, int>();

        foreach (var entry in entries)
        {
            foreach (var tag in entry.TagList)
            {
                if (tagCounts.ContainsKey(tag))
                    tagCounts[tag]++;
                else
                    tagCounts[tag] = 1;
            }
        }

        return tagCounts;
    }
}
