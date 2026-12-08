using System.Text.Json;
using GrammaQuest.Domain.Questions;

namespace GrammaQuest.Features.Challenge;

public static class ChallengeContentLoader
{
    private sealed class ChallengeBankDto
    {
        public List<LevelDto> Levels { get; set; } = new();
    }

    private sealed class LevelDto
    {
        public string Name { get; set; } = string.Empty;
        public int PassingScore { get; set; }
        public List<QuestionDto> Questions { get; set; } = new();
    }

    private sealed class QuestionDto
    {
        public string Id { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new();
        public string Correct { get; set; } = string.Empty;
        public string Explanation { get; set; } = string.Empty;
        public int Points { get; set; } = 1;
    }

    public static IReadOnlyList<GameLevel> LoadFromFile(string? filePath = null)
    {
        string resolvedPath = string.IsNullOrWhiteSpace(filePath)
            ? Path.Combine(AppContext.BaseDirectory, "Content", "ChallengeLevels.json")
            : filePath;

        if (!File.Exists(resolvedPath))
        {
            throw new FileNotFoundException($"Challenge content file not found: '{resolvedPath}'.", resolvedPath);
        }

        string json = File.ReadAllText(resolvedPath);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        ChallengeBankDto? bank = JsonSerializer.Deserialize<ChallengeBankDto>(json, options);

        if (bank?.Levels is null || bank.Levels.Count == 0)
        {
            throw new InvalidDataException("Challenge levels configuration is empty or invalid.");
        }

        return bank.Levels.Select(CreateLevel).ToList().AsReadOnly();
    }

    private static GameLevel CreateLevel(LevelDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new InvalidDataException("Challenge level name cannot be empty.");
        }

        List<Question> questions = dto.Questions.Select(CreateQuestion).ToList();

        return dto.Name.Trim().ToLowerInvariant() switch
        {
            "easy" => new EasyLevel(dto.PassingScore, questions),
            "normal" => new NormalLevel(dto.PassingScore, questions),
            "hard" => new HardLevel(dto.PassingScore, questions),
            _ => throw new InvalidDataException($"Unknown challenge level '{dto.Name}'.")
        };
    }

    private static Question CreateQuestion(QuestionDto q)
    {
        int points = q.Points > 0 ? q.Points : 1;

        return q.Type.Trim().ToLowerInvariant() switch
        {
            "multiple_choice" => new MultipleChoiceQuestion(
                q.Id, q.Text, q.Options, q.Correct, q.Explanation, points),

            "true_false" => CreateTrueFalseQuestion(q, points),

            _ => throw new InvalidQuestionException($"Unknown question type '{q.Type}' on question '{q.Id}'.")
        };
    }

    private static TrueFalseQuestion CreateTrueFalseQuestion(QuestionDto q, int points)
    {
        if (!bool.TryParse(q.Correct?.Trim(), out bool correctAnswer))
        {
            throw new InvalidQuestionException($"Invalid boolean answer '{q.Correct}' on question '{q.Id}'.");
        }

        return new TrueFalseQuestion(q.Id, q.Text, correctAnswer, q.Explanation, points);
    }
}
