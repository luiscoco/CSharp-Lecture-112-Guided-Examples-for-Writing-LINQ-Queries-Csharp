namespace GuidedLinqQueriesLab.Models;

public sealed class Student
{
    public int Id { get; init; }
    public string FirstName { get; init; } = "";
    public string LastName { get; init; } = "";
    public string Country { get; init; } = "";
    public int Score { get; init; }
    public int EnrollmentYear { get; init; }
    public bool IsActive { get; init; }

    public string FullName => $"{FirstName} {LastName}";
}
