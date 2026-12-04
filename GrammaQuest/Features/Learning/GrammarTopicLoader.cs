using System.Text.Json;

namespace GrammaQuest.Features.Learning;

public static class GrammarTopicLoader
{
    private sealed class TopicDto
    {
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Pattern { get; set; } = "";
        public List<string> Examples { get; set; } = new();
    }

    public static List<LearningMaterial> Load(string? path = null)
    {
        path ??= Path.Combine(AppContext.BaseDirectory, "Content", "GrammarTopics.json");

        var json = File.ReadAllText(path);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var topics = JsonSerializer.Deserialize<List<TopicDto>>(json, options) ?? new();

        return topics
            .Select(t => new LearningMaterial(t.Title, t.Description, t.Pattern, t.Examples))
            .ToList();
    }
}