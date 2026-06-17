using GuidedLinqQueriesLab.Demos;

var menuItems = new (string Title, Action Run)[]
{
    ("Basic Query Anatomy Demo", BasicQueryAnatomyDemo.Run),
    ("Filtering Demo", FilteringDemo.Run),
    ("Layered Filtering Demo", LayeredFilteringDemo.Run),
    ("Ordering Demo", OrderingDemo.Run),
    ("Grouping Demo", GroupingDemo.Run),
    ("Let Keyword Demo", LetKeywordDemo.Run),
    ("Projection Demo", ProjectionDemo.Run),
    ("Join Demo", JoinDemo.Run),
    ("Enrollment Report Demo", EnrollmentReportDemo.Run),
    ("Deferred Execution Demo", DeferredExecutionDemo.Run),
    ("Query Refinement Demo", QueryRefinementDemo.Run),
    ("Query Syntax vs Method Syntax Demo", QuerySyntaxVsMethodSyntaxDemo.Run),
    ("Aggregation Demo", AggregationDemo.Run),
    ("Grouped Report Demo", GroupedReportDemo.Run),
    ("LINQ Refactoring Demo", LinqRefactoringDemo.Run),
    ("Dynamic Query Composition Demo", DynamicQueryCompositionDemo.Run),
    ("Student Challenges", StudentChallenges.Run),
    ("Student Challenge Solutions", StudentChallenges.ShowSolutions)
};

while (true)
{
    ClearScreen();
    Console.WriteLine("Guided LINQ Queries Lab");
    Console.WriteLine("=======================");

    for (var i = 0; i < menuItems.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {menuItems[i].Title}");
    }

    Console.WriteLine("0. Exit");
    Console.Write("\nChoose an example: ");
    var input = Console.ReadLine();

    if (input == "0")
    {
        return;
    }

    if (int.TryParse(input, out var choice) && choice >= 1 && choice <= menuItems.Length)
    {
        ClearScreen();
        menuItems[choice - 1].Run();
        Console.WriteLine("\nPress Enter to return to the menu...");
        Console.ReadLine();
    }
}

static void ClearScreen()
{
    try
    {
        Console.Clear();
    }
    catch (IOException)
    {
        Console.WriteLine();
    }
}
