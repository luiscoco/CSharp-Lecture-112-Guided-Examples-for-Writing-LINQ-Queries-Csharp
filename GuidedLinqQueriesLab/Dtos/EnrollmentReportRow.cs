namespace GuidedLinqQueriesLab.Dtos;

public sealed record EnrollmentReportRow(
    string StudentName,
    string Country,
    string CourseTitle,
    string DepartmentName,
    string InstructorName,
    int Grade,
    string Status);
