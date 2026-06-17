namespace GuidedLinqQueriesLab.Models;

public sealed class Enrollment
{
    public int Id { get; init; }
    public int StudentId { get; init; }
    public int CourseId { get; init; }
    public int Grade { get; init; }
    public DateOnly EnrolledOn { get; init; }
}
