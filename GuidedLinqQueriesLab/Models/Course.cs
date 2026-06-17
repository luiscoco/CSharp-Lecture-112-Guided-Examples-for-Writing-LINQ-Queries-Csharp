namespace GuidedLinqQueriesLab.Models;

public sealed class Course
{
    public int Id { get; init; }
    public string Title { get; init; } = "";
    public int DepartmentId { get; init; }
    public int InstructorId { get; init; }
    public int Hours { get; init; }
    public string Level { get; init; } = "";
}
