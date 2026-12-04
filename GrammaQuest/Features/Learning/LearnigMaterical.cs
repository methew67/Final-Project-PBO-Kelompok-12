namespace GrammaQuest.Features.Learning;

public class LearningMaterial
{
    private readonly string title;
    private readonly string description;
    private readonly string pattern;
    private readonly List<string> examples;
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

    public bool IsCompleted() => isCompleted;

    // Dipanggil setelah kuis materi ini lulus (nanti disambung ke event QuizCompleted)
    public void MarkCompleted() => isCompleted = true;

    public string DisplayMaterial()
    {
        return $"{title}\n\n{description}\n\nPola: {pattern}\n\nContoh:\n- {string.Join("\n- ", examples)}";
    }
}