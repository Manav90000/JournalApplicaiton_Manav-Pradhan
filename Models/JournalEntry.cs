using SQLite;

namespace MindFlow.Models;

public class JournalEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty; // Markdown or Pure Text
    public string ContentHtml { get; set; } = string.Empty; // Rendered HTML for display optimization

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Moods
    public string PrimaryMood { get; set; } = string.Empty;
    public string SecondaryMoods { get; set; } = string.Empty; // Comma separated

    // Tags
    public string Tags { get; set; } = string.Empty; // Comma separated entry tags

    // Analytics Helper
    public int WordCount => string.IsNullOrWhiteSpace(Content) ? 0 : Content.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;

    // Helper to get list
    [Ignore]
    public List<string> SecondaryMoodList 
    {
        get => string.IsNullOrEmpty(SecondaryMoods) ? new List<string>() : SecondaryMoods.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
        set => SecondaryMoods = string.Join(",", value);
    }

    [Ignore]
    public List<string> TagList
    {
        get => string.IsNullOrEmpty(Tags) ? new List<string>() : Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
        set => Tags = string.Join(",", value);
    }
}
