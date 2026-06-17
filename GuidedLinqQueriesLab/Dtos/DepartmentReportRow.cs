namespace GuidedLinqQueriesLab.Dtos;

public sealed record DepartmentReportRow(
    string DepartmentName,
    int CourseCount,
    int EnrollmentCount,
    double AverageGrade,
    int BestStudentScore,
    int TotalCourseHours);
