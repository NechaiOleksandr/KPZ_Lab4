public class TextDocument
{
    public string Content { get; set; }
    public DateTime LastModified { get; set; }

    public TextDocument(string content)
    {
        Content = content;
        LastModified = DateTime.Now;
    }

    public TextDocument Clone() => new TextDocument(Content) { LastModified = this.LastModified };
}

public class TextMemento
{
    private readonly TextDocument _documentState;

    public TextMemento(TextDocument state)
    {
        _documentState = state.Clone();
    }

    public TextDocument GetState() => _documentState;
}

public class TextEditor
{
    private TextDocument _currentDocument;

    public TextEditor()
    {
        _currentDocument = new TextDocument("");
    }

    public void Type(string text)
    {
        _currentDocument.Content += text;
        _currentDocument.LastModified = DateTime.Now;
    }

    public void Show()
    {
        Console.WriteLine($"\"{_currentDocument.Content}\" (Змінено: {_currentDocument.LastModified:HH:mm:ss})");
    }

    public TextMemento CreateSave()
    {
        Console.WriteLine("Збереження стану...");
        return new TextMemento(_currentDocument);
    }

    public void Restore(TextMemento memento)
    {
        if (memento != null)
        {
            _currentDocument = memento.GetState();
            Console.WriteLine("Стан відновлено.");
        }
    }
}

public class EditorHistory
{
    private readonly Stack<TextMemento> _history = new Stack<TextMemento>();

    public void Push(TextMemento memento) => _history.Push(memento);

    public TextMemento Pop()
    {
        if (_history.Count > 0) return _history.Pop();
        Console.WriteLine("Історія порожня.");
        return null;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        TextEditor editor = new TextEditor();
        EditorHistory history = new EditorHistory();

        editor.Type("Hello,");
        editor.Show();
        history.Push(editor.CreateSave());
        Console.WriteLine();

        editor.Type(" wrld?");
        editor.Show();
        history.Push(editor.CreateSave());

        Console.WriteLine("\n[Скасування останньої дії]");
        editor.Restore(history.Pop());
        editor.Show();

        Console.WriteLine("\n[Скасування до початкового стану]");
        editor.Restore(history.Pop());
        editor.Show();
        Console.WriteLine();

        editor.Type(" world!");
        editor.Show();
        history.Push(editor.CreateSave());
    }
}