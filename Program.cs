using System.Diagnostics;
using System.Text.RegularExpressions;

var textPath = Path.Combine(AppContext.BaseDirectory, "input.txt");
if (!File.Exists(textPath))
{
    textPath = "input.txt";
}

var text = File.ReadAllText(textPath);
var words = Regex
    .Matches(text, @"[\p{L}\p{N}]+")
    .Select(match => match.Value)
    .ToArray();

Console.WriteLine($"Words count: {words.Length}");

RunMeasured("List<T>", () => InsertIntoMiddleOfList(words));
RunMeasured("LinkedList<T>", () => InsertIntoMiddleOfLinkedList(words));

static void RunMeasured(string title, Func<int> action)
{
    action();
    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();

    var stopwatch = Stopwatch.StartNew();
    var count = action();
    stopwatch.Stop();

    Console.WriteLine($"{title}: {stopwatch.ElapsedMilliseconds} ms, items: {count}");
}

static int InsertIntoMiddleOfList(string[] words)
{
    var list = new List<string>();

    foreach (var word in words)
    {
        list.Insert(list.Count / 2, word);
    }

    return list.Count;
}

static int InsertIntoMiddleOfLinkedList(string[] words)
{
    var list = new LinkedList<string>();
    LinkedListNode<string>? middle = null;

    foreach (var word in words)
    {
        if (middle is null)
        {
            middle = list.AddFirst(word);
            continue;
        }

        var countBeforeInsert = list.Count;
        var inserted = list.AddBefore(middle, word);

        if (countBeforeInsert % 2 == 0)
        {
            middle = inserted;
        }
    }

    return list.Count;
}
