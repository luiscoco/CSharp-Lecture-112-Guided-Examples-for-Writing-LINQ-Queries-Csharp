namespace GuidedLinqQueriesLab.Models;

public sealed class Instructor
{
    public int Id { get; init; }
    public string FirstName { get; init; } = "";
    public string LastName { get; init; } = "";

    public string FullName => $"{FirstName} {LastName}";
}
