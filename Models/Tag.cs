using SQLite;

namespace MindFlow.Models;

public class Tag
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    
    [Unique]
    public string Name { get; set; } = string.Empty;
    
    public string Category { get; set; } = "General"; // e.g., "Work", "Hobby"
    public bool IsPreBuilt { get; set; } = false;
}
