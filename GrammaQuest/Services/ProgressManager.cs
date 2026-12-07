using System.Text.Json;
using GrammaQuest.Abstractions;
using GrammaQuest.Domain;
using GrammaQuest.Infrastructure;

namespace GrammaQuest.Services;

public class ProgressManager
{
    private const double PassingRatio = 0.7;

    private readonly IStorage _storage;
    private readonly HashSet<string> _completedMaterials;
    private readonly HashSet<string> _unlockedLevels;
    private readonly Dictionary<string, int> _levelHighScores;
    private readonly int _totalMaterials;

    public ProgressManager(IStorage storage, int totalMaterials = 4)
    {
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        _totalMaterials = totalMaterials > 0 ? totalMaterials : 4;

        _completedMaterials = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        _unlockedLevels = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Easy" };
        _levelHighScores = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    }

    public int CompletedMaterialsCount => _completedMaterials.Count;
    public int TotalMaterialsCount => _totalMaterials;
    public bool IsChallengeModeUnlocked => _completedMaterials.Count >= _totalMaterials;

    public string HighestUnlockedLevel
    {
        get
        {
            if (_unlockedLevels.Contains("Hard")) return "Hard";
            if (_unlockedLevels.Contains("Normal")) return "Normal";
            return "Easy";
        }
    }

    public void SubscribeToQuizManager(QuizManager quizManager)
    {
        ArgumentNullException.ThrowIfNull(quizManager);
        quizManager.QuizCompleted -= OnQuizCompleted;
        quizManager.QuizCompleted += OnQuizCompleted;
    }

    private void OnQuizCompleted(object? sender, QuizCompletedEventArgs e)
    {
        QuizResult result = e.Result;

        if (!result.QuizTitle.StartsWith("Kuis ", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        int passingScore = (int)Math.Ceiling(result.MaximumScore * PassingRatio);
        if (result.EarnedScore >= passingScore)
        {
            MarkMaterialCompleted(result.QuizId);
        }
    }

    public void UpdateProgress()
    {
        SaveProgress();
    }

    public void MarkMaterialCompleted(string materialId)
    {
        if (string.IsNullOrWhiteSpace(materialId)) return;

        if (_completedMaterials.Add(materialId.Trim()))
        {
            UpdateProgress();
        }
    }

    public void RecordLevelResult(string levelName, int score, string? nextLevelName = null)
    {
        if (string.IsNullOrWhiteSpace(levelName)) return;

        string normalizedLevel = levelName.Trim();
        int currentHighScore = _levelHighScores.GetValueOrDefault(normalizedLevel, 0);
        if (score > currentHighScore)
        {
            _levelHighScores[normalizedLevel] = score;
        }

        if (!string.IsNullOrWhiteSpace(nextLevelName))
        {
            _unlockedLevels.Add(nextLevelName.Trim());
        }

        UpdateProgress();
    }

    public void SaveProgress()
    {
        var snapshot = new ProgressSnapshot
        {
            CompletedMaterials = _completedMaterials.ToList(),
            UnlockedLevels = _unlockedLevels.ToList(),
            LevelHighScores = new Dictionary<string, int>(_levelHighScores, StringComparer.OrdinalIgnoreCase)
        };

        string json = JsonSerializer.Serialize(snapshot, new JsonSerializerOptions { WriteIndented = true });
        _storage.Save(json);
    }

    public void LoadProgress()
    {
        ResetState();

        try
        {
            string rawJson = _storage.Load();
            if (string.IsNullOrWhiteSpace(rawJson))
            {
                return;
            }

            var snapshot = JsonSerializer.Deserialize<ProgressSnapshot>(rawJson);
            if (snapshot is null)
            {
                throw new ProgressStorageException("Progress data is empty or invalid.");
            }

            foreach (string material in snapshot.CompletedMaterials)
            {
                if (!string.IsNullOrWhiteSpace(material))
                    _completedMaterials.Add(material.Trim());
            }

            foreach (string level in snapshot.UnlockedLevels)
            {
                if (!string.IsNullOrWhiteSpace(level))
                    _unlockedLevels.Add(level.Trim());
            }

            foreach (var entry in snapshot.LevelHighScores)
            {
                if (!string.IsNullOrWhiteSpace(entry.Key))
                    _levelHighScores[entry.Key.Trim()] = entry.Value;
            }
        }
        catch (JsonException ex)
        {
            ResetState();
            throw new ProgressStorageException("Progress file is corrupted.", ex);
        }
        catch (ProgressStorageException)
        {
            ResetState();
            throw;
        }
    }

    public bool IsMaterialCompleted(string materialId) =>
        !string.IsNullOrWhiteSpace(materialId) && _completedMaterials.Contains(materialId.Trim());

    public bool IsLevelUnlocked(string levelName) =>
        !string.IsNullOrWhiteSpace(levelName) && _unlockedLevels.Contains(levelName.Trim());

    public int GetLevelHighScore(string levelName) =>
        string.IsNullOrWhiteSpace(levelName) ? 0 : _levelHighScores.GetValueOrDefault(levelName.Trim(), 0);

    public string GetProgressSummary() =>
        $"Progress: {CompletedMaterialsCount}/{TotalMaterialsCount} materials completed | Unlocked level: {HighestUnlockedLevel}";

    private void ResetState()
    {
        _completedMaterials.Clear();
        _unlockedLevels.Clear();
        _unlockedLevels.Add("Easy");
        _levelHighScores.Clear();
    }

    private sealed class ProgressSnapshot
    {
        public List<string> CompletedMaterials { get; set; } = new();
        public List<string> UnlockedLevels { get; set; } = new() { "Easy" };
        public Dictionary<string, int> LevelHighScores { get; set; } = new();
    }
}