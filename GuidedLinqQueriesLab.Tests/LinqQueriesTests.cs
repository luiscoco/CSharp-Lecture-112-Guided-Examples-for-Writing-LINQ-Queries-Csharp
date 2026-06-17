using GuidedLinqQueriesLab.Data;
using GuidedLinqQueriesLab.Models;
using GuidedLinqQueriesLab.Services;

namespace GuidedLinqQueriesLab.Tests;

[TestClass]
public sealed class LinqQueriesTests
{
    [TestMethod]
    public void StudentsByMinimumScore_ReturnsOnlyMatchingStudents()
    {
        // Arrange
        var students = SampleData.GetStudents();

        // Act
        var results = LinqQueries.StudentsByMinimumScore(students, 90).ToList();

        // Assert
        Assert.IsNotEmpty(results);
        Assert.IsTrue(results.All(student => student.Score >= 90));
    }

    [TestMethod]
    public void StudentsByCountry_ReturnsOnlyRequestedCountry()
    {
        // Arrange
        var students = SampleData.GetStudents();

        // Act
        var results = LinqQueries.StudentsByCountry(students, "Spain").ToList();

        // Assert
        Assert.HasCount(3, results);
        Assert.IsTrue(results.All(student => student.Country == "Spain"));
    }

    [TestMethod]
    public void StudentsOrderedByScoreDescending_OrdersHighestScoreFirst()
    {
        // Arrange
        var students = SampleData.GetStudents();

        // Act
        var results = LinqQueries.StudentsOrderedByScoreDescending(students).ToList();

        // Assert
        Assert.AreEqual(96, results[0].Score);
        CollectionAssert.AreEqual(results.OrderByDescending(student => student.Score).ToList(), results);
    }

    [TestMethod]
    public void StudentsGroupedByCountry_CreatesCountryGroups()
    {
        // Arrange
        var students = SampleData.GetStudents();

        // Act
        var groups = LinqQueries.StudentsGroupedByCountry(students).ToDictionary(group => group.Key, group => group.Count());

        // Assert
        Assert.AreEqual(3, groups["Spain"]);
        Assert.AreEqual(1, groups["Italy"]);
    }

    [TestMethod]
    public void CoursesGroupedByDepartment_CreatesDepartmentGroups()
    {
        // Arrange
        var courses = SampleData.GetCourses();

        // Act
        var groups = LinqQueries.CoursesGroupedByDepartment(courses).ToDictionary(group => group.Key, group => group.Count());

        // Assert
        Assert.AreEqual(4, groups[1]);
        Assert.AreEqual(1, groups[4]);
    }

    [TestMethod]
    public void JoinStudentsWithEnrollments_ReturnsOnlyEnrolledStudents()
    {
        // Arrange
        var students = SampleData.GetStudents();
        var enrollments = SampleData.GetEnrollments();

        // Act
        var results = LinqQueries.JoinStudentsWithEnrollments(students, enrollments).ToList();

        // Assert
        Assert.HasCount(enrollments.Count, results);
        Assert.IsTrue(results.All(row => row.Student.Id == row.Enrollment.StudentId));
    }

    [TestMethod]
    public void AverageGradeByCourse_CalculatesAverageGrades()
    {
        // Arrange
        var courses = SampleData.GetCourses();
        var enrollments = SampleData.GetEnrollments();

        // Act
        var csharpAverage = LinqQueries.AverageGradeByCourse(courses, enrollments)
            .Single(row => row.Course.Title == "C# Fundamentals")
            .AverageGrade;

        // Assert
        Assert.AreEqual(80.33333333333333, csharpAverage, 0.001);
    }

    [TestMethod]
    public void CoursesWithNoEnrollments_FindsUnenrolledCourses()
    {
        // Arrange
        var courses = SampleData.GetCourses();
        var enrollments = SampleData.GetEnrollments();

        // Act
        var results = LinqQueries.CoursesWithNoEnrollments(courses, enrollments).ToList();

        // Assert
        Assert.HasCount(1, results);
        Assert.AreEqual("Cloud Architecture", results[0].Title);
    }

    [TestMethod]
    public void StudentsWithNoEnrollments_FindsStudentsWithoutEnrollments()
    {
        // Arrange
        var students = SampleData.GetStudents();
        var enrollments = SampleData.GetEnrollments();

        // Act
        var results = LinqQueries.StudentsWithNoEnrollments(students, enrollments).ToList();

        // Assert
        CollectionAssert.AreEquivalent(new[] { "Ana Lopez", "Olivia Chen" }, results.Select(student => student.FullName).ToArray());
    }

    [TestMethod]
    public void DeferredExecution_IncludesItemsAddedBeforeEnumeration()
    {
        // Arrange
        var students = SampleData.GetStudents();
        var query = LinqQueries.StudentsByMinimumScore(students, 90);

        // Act
        students.Add(new Student { Id = 99, FirstName = "New", LastName = "Student", Country = "Spain", Score = 90, EnrollmentYear = 2025, IsActive = true });
        var results = query.ToList();

        // Assert
        Assert.IsTrue(results.Any(student => student.Id == 99));
    }

    [TestMethod]
    public void ImmediateExecution_WithToList_DoesNotIncludeItemsAddedLater()
    {
        // Arrange
        var students = SampleData.GetStudents();
        var materializedList = LinqQueries.StudentsByMinimumScore(students, 90).ToList();

        // Act
        students.Add(new Student { Id = 100, FirstName = "Later", LastName = "Student", Country = "Spain", Score = 95, EnrollmentYear = 2025, IsActive = true });

        // Assert
        Assert.IsFalse(materializedList.Any(student => student.Id == 100));
    }

    [TestMethod]
    public void ComposeStudentQuery_AppliesOptionalFiltersAndOrdering()
    {
        // Arrange
        var students = SampleData.GetStudents();

        // Act
        var results = LinqQueries.ComposeStudentQuery(
            students,
            onlyActive: true,
            minimumScore: 80,
            countryFilter: "Spain",
            nameSearchText: null,
            orderByScoreDescending: true);

        // Assert
        CollectionAssert.AreEqual(new[] { "Lucia Garcia", "Mateo Santos" }, results.Select(student => student.FullName).ToArray());
    }
}
