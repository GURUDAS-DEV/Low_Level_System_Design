// YAGNI: You Aren't Gonna Need It.
// Build what today's requirement needs, not what a future one might.
//
// Requirement: save a note and read it back.
// Tempting extras nobody asked for: storage providers, encryption, versioning.
class NoteStore
{
    private readonly Dictionary<string, string> notes = new Dictionary<string, string>();

    public void Save(string title, string text) => notes[title] = text;

    public string? Read(string title) => notes.GetValueOrDefault(title);
}

class Program
{
    public static void Main()
    {
        NoteStore store = new NoteStore();
        store.Save("Shopping", "Milk, bread");
        Console.WriteLine(store.Read("Shopping"));
    }
}
