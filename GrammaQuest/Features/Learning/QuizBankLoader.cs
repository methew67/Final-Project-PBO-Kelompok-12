using System.Text.Json;
using GrammaQuest.Domain;
using GrammaQuest.Domain.Questions;

namespace GrammaQuest.Features.Learning;

public static class QuizBankLoader
{
    private const int PointsPerQuestion = 1;

    private sealed class BankDto
    {
        public List<TopicDto> Topics { get; set; } = new();
    }

    private sealed class TopicDto
    {
        public string Topic { get; set; } = "";
        public List<QuestionDto> Questions { get; set; } = new();
    }

    private sealed class QuestionDto
    {
        public string Id { get; set; } = "";
        public string Type { get; set; } = "";
        public string Text { get; set; } = "";
        public List<string> Options { get; set; } = new();
        public string Correct { get; set; } = "";
        public string Explanation { get; set; } = "";
    }

    // Membaca GrammarQuiz.json lalu memasang satu Quiz ke tiap LearningMaterial (cocok lewat judul materi)
    public static void AttachTo(IEnumerable<LearningMaterial> materials, string? path = null)
    {
        path ??= Path.Combine(AppContext.BaseDirectory, "Content", "GrammarQuiz.json");

        var json = File.ReadAllText(path);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var bank = JsonSerializer.Deserialize<BankDto>(json, options) ?? new BankDto();

        var quizzes = bank.Topics.ToDictionary(
            t => t.Topic,
            t => BuildQuiz(t),
            StringComparer.OrdinalIgnoreCase);

        foreach (var material in materials)
        {
            if (!quizzes.TryGetValue(material.Title, out var quiz))
                throw new InvalidQuestionException($"Bank soal untuk materi '{material.Title}' tidak ditemukan.");

            material.AttachQuiz(quiz);
        }
    }

    private static Quiz BuildQuiz(TopicDto topic)
    {
        var questions = topic.Questions.Select(CreateQuestion).ToList();
        string id = topic.Topic.ToLowerInvariant().Replace(' ', '-');
        return new Quiz(id, $"Kuis {topic.Topic}", questions);
    }

    private static Question CreateQuestion(QuestionDto q)
    {
        return q.Type switch
        {
            "multiple_choice" => new MultipleChoiceQuestion(
                q.Id, q.Text, q.Options, q.Correct, q.Explanation, PointsPerQuestion),

            "true_false" => new TrueFalseQuestion(
                q.Id, q.Text, bool.Parse(q.Correct), q.Explanation, PointsPerQuestion),

            _ => throw new InvalidQuestionException($"Tipe soal '{q.Type}' pada {q.Id} tidak dikenal.")
        };
    }
}