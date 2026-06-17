using GuidedLinqQueriesLab.Models;

namespace GuidedLinqQueriesLab.Data;

public static class SampleData
{
    // LINQ always starts with a data source. These lists are the in-memory data
    // sources used by every guided example in this practice lab.
    public static List<Student> GetStudents() =>
    [
        new() { Id = 1, FirstName = "Lucia", LastName = "Garcia", Country = "Spain", Score = 94, EnrollmentYear = 2022, IsActive = true },
        new() { Id = 2, FirstName = "Mateo", LastName = "Santos", Country = "Spain", Score = 82, EnrollmentYear = 2021, IsActive = true },
        new() { Id = 3, FirstName = "Sofia", LastName = "Rossi", Country = "Italy", Score = 73, EnrollmentYear = 2020, IsActive = true },
        new() { Id = 4, FirstName = "Noah", LastName = "Smith", Country = "United States", Score = 67, EnrollmentYear = 2023, IsActive = false },
        new() { Id = 5, FirstName = "Emma", LastName = "Brown", Country = "United Kingdom", Score = 91, EnrollmentYear = 2022, IsActive = true },
        new() { Id = 6, FirstName = "Hugo", LastName = "Martin", Country = "France", Score = 88, EnrollmentYear = 2024, IsActive = true },
        new() { Id = 7, FirstName = "Ana", LastName = "Lopez", Country = "Spain", Score = 59, EnrollmentYear = 2021, IsActive = false },
        new() { Id = 8, FirstName = "Mila", LastName = "Kowalski", Country = "Poland", Score = 96, EnrollmentYear = 2023, IsActive = true },
        new() { Id = 9, FirstName = "Liam", LastName = "Wilson", Country = "Canada", Score = 78, EnrollmentYear = 2024, IsActive = true },
        new() { Id = 10, FirstName = "Olivia", LastName = "Chen", Country = "Singapore", Score = 85, EnrollmentYear = 2020, IsActive = true }
    ];

    public static List<Department> GetDepartments() =>
    [
        new() { Id = 1, Name = "Technology" },
        new() { Id = 2, Name = "Business" },
        new() { Id = 3, Name = "Design" },
        new() { Id = 4, Name = "Languages" }
    ];

    public static List<Instructor> GetInstructors() =>
    [
        new() { Id = 1, FirstName = "Elena", LastName = "Navarro" },
        new() { Id = 2, FirstName = "James", LastName = "Parker" },
        new() { Id = 3, FirstName = "Priya", LastName = "Shah" },
        new() { Id = 4, FirstName = "Marco", LastName = "Bianchi" }
    ];

    public static List<Course> GetCourses() =>
    [
        new() { Id = 1, Title = "C# Fundamentals", DepartmentId = 1, InstructorId = 1, Hours = 32, Level = "Beginner" },
        new() { Id = 2, Title = "LINQ in Practice", DepartmentId = 1, InstructorId = 1, Hours = 28, Level = "Intermediate" },
        new() { Id = 3, Title = "Advanced Web APIs", DepartmentId = 1, InstructorId = 2, Hours = 42, Level = "Advanced" },
        new() { Id = 4, Title = "Business Analytics", DepartmentId = 2, InstructorId = 3, Hours = 36, Level = "Intermediate" },
        new() { Id = 5, Title = "Product Design Basics", DepartmentId = 3, InstructorId = 4, Hours = 24, Level = "Beginner" },
        new() { Id = 6, Title = "Spanish for Developers", DepartmentId = 4, InstructorId = 4, Hours = 18, Level = "Beginner" },
        new() { Id = 7, Title = "Cloud Architecture", DepartmentId = 1, InstructorId = 2, Hours = 45, Level = "Advanced" }
    ];

    public static List<Enrollment> GetEnrollments() =>
    [
        new() { Id = 1, StudentId = 1, CourseId = 1, Grade = 96, EnrolledOn = new DateOnly(2024, 1, 15) },
        new() { Id = 2, StudentId = 1, CourseId = 2, Grade = 92, EnrolledOn = new DateOnly(2024, 2, 10) },
        new() { Id = 3, StudentId = 2, CourseId = 1, Grade = 84, EnrolledOn = new DateOnly(2023, 9, 5) },
        new() { Id = 4, StudentId = 2, CourseId = 4, Grade = 79, EnrolledOn = new DateOnly(2024, 3, 3) },
        new() { Id = 5, StudentId = 3, CourseId = 5, Grade = 74, EnrolledOn = new DateOnly(2022, 11, 12) },
        new() { Id = 6, StudentId = 4, CourseId = 1, Grade = 61, EnrolledOn = new DateOnly(2023, 6, 1) },
        new() { Id = 7, StudentId = 5, CourseId = 3, Grade = 89, EnrolledOn = new DateOnly(2024, 4, 18) },
        new() { Id = 8, StudentId = 5, CourseId = 4, Grade = 94, EnrolledOn = new DateOnly(2024, 5, 20) },
        new() { Id = 9, StudentId = 6, CourseId = 2, Grade = 86, EnrolledOn = new DateOnly(2025, 1, 8) },
        new() { Id = 10, StudentId = 8, CourseId = 3, Grade = 98, EnrolledOn = new DateOnly(2025, 2, 14) },
        new() { Id = 11, StudentId = 8, CourseId = 4, Grade = 91, EnrolledOn = new DateOnly(2025, 2, 16) },
        new() { Id = 12, StudentId = 9, CourseId = 6, Grade = 80, EnrolledOn = new DateOnly(2025, 3, 12) }
    ];
}
