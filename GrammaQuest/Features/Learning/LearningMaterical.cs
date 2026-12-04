using GrammaQuest.Domain;

namespace GrammaQuest.Features.Learning;

public class LearningMaterial
{
    private readonly string title;
    private readonly string description;
    private readonly string pattern;
    private readonly List<string> examples;
    private Quiz? quiz;
    private bool isCompleted;

    public LearningMaterial(string title, string description, string pattern, IEnumerable<string> examples)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Judul materi tidak boleh kosong.", nameof(title));

        this.title = title;
        this.description = description;
        this.pattern = pattern;
        this.examples = examples.ToList();
    }

    public string Title => title;
    public string Description => description;
    public string Pattern => pattern;
    public IReadOnlyList<string> Examples => examples;

    // Komposisi: satu materi memiliki satu Quiz (K2)
    public Quiz? Quiz => quiz;

    public void AttachQuiz(Quiz quiz)
    {
        ArgumentNullException.ThrowIfNull(quiz);
        this.quiz = quiz;
    }

    public bool IsCompleted() => isCompleted;

    public void MarkCompleted() => isCompleted = true;

    public string DisplayMaterial()
    {
        return $"{title}\n\n{description}\n\nPola: {pattern}\n\nContoh:\n- {string.Join("\n- ", examples)}";
    }
}