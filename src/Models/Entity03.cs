using System;

namespace KanbanApi.Models;

/// <summary>Auto-generated demo entity #03.</summary>
public class Entity03
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public bool Archived { get; set; }
    public int OwnerId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public string Slug() => Name.ToLowerInvariant().Replace(' ', '-');
}
