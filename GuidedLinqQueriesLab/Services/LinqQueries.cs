using GuidedLinqQueriesLab.Dtos;
using GuidedLinqQueriesLab.Models;

namespace GuidedLinqQueriesLab.Services;

public static class LinqQueries
{
    public static IEnumerable<Student> StudentsByMinimumScore(IEnumerable<Student> students, int minimumScore) =>
        from student in students
        where student.Score >= minimumScore
        select student;

    public static IEnumerable<Student> StudentsByCountry(IEnumerable<Student> students, string country) =>
        from student in students
        where student.Country.Equals(country, StringComparison.OrdinalIgnoreCase)
        select student;

    public static IEnumerable<Student> StudentsOrderedByScoreDescending(IEnumerable<Student> students) =>
        students.OrderByDescending(student => student.Score);

    public static IEnumerable<IGrouping<string, Student>> StudentsGroupedByCountry(IEnumerable<Student> students) =>
        from student in students
        group student by student.Country;

    public static IEnumerable<IGrouping<int, Course>> CoursesGroupedByDepartment(IEnumerable<Course> courses) =>
        from course in courses
        group course by course.DepartmentId;

    public static IEnumerable<(Student Student, Enrollment Enrollment)> JoinStudentsWithEnrollments(
        IEnumerable<Student> students,
        IEnumerable<Enrollment> enrollments) =>
        from student in students
        join enrollment in enrollments on student.Id equals enrollment.StudentId
        select (student, enrollment);

    public static IEnumerable<(Course Course, double AverageGrade)> AverageGradeByCourse(
        IEnumerable<Course> courses,
        IEnumerable<Enrollment> enrollments) =>
        from course in courses
        join enrollment in enrollments on course.Id equals enrollment.CourseId into courseEnrollments
        where courseEnrollments.Any()
        select (course, courseEnrollments.Average(enrollment => enrollment.Grade));

    public static IEnumerable<Course> CoursesWithNoEnrollments(IEnumerable<Course> courses, IEnumerable<Enrollment> enrollments) =>
        from course in courses
        where !enrollments.Any(enrollment => enrollment.CourseId == course.Id)
        select course;

    public static IEnumerable<Student> StudentsWithNoEnrollments(IEnumerable<Student> students, IEnumerable<Enrollment> enrollments) =>
        from student in students
        where !enrollments.Any(enrollment => enrollment.StudentId == student.Id)
        select student;

    public static List<Student> ComposeStudentQuery(
        IEnumerable<Student> students,
        bool onlyActive,
        int? minimumScore,
        string? countryFilter,
        string? nameSearchText,
        bool orderByScoreDescending)
    {
        IEnumerable<Student> query = students;

        if (onlyActive)
        {
            query = query.Where(student => student.IsActive);
        }

        if (minimumScore.HasValue)
        {
            query = query.Where(student => student.Score >= minimumScore.Value);
        }

        if (!string.IsNullOrWhiteSpace(countryFilter))
        {
            query = query.Where(student => student.Country.Equals(countryFilter, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(nameSearchText))
        {
            query = query.Where(student => student.FullName.Contains(nameSearchText, StringComparison.OrdinalIgnoreCase));
        }

        if (orderByScoreDescending)
        {
            query = query.OrderByDescending(student => student.Score);
        }

        return query.ToList();
    }

    public static IEnumerable<EnrollmentReportRow> BuildEnrollmentReport(
        IEnumerable<Student> students,
        IEnumerable<Course> courses,
        IEnumerable<Enrollment> enrollments,
        IEnumerable<Instructor> instructors,
        IEnumerable<Department> departments) =>
        from enrollment in enrollments
        join student in students on enrollment.StudentId equals student.Id
        join course in courses on enrollment.CourseId equals course.Id
        join department in departments on course.DepartmentId equals department.Id
        join instructor in instructors on course.InstructorId equals instructor.Id
        let status = enrollment.Grade >= 70 ? "Passed" : "Failed"
        orderby department.Name, student.LastName, student.FirstName
        select new EnrollmentReportRow(
            student.FullName,
            student.Country,
            course.Title,
            department.Name,
            instructor.FullName,
            enrollment.Grade,
            status);

    public static IEnumerable<DepartmentReportRow> BuildDepartmentReport(
        IEnumerable<Student> students,
        IEnumerable<Course> courses,
        IEnumerable<Enrollment> enrollments,
        IEnumerable<Department> departments)
    {
        var joinedRows =
            from department in departments
            join course in courses on department.Id equals course.DepartmentId
            join enrollment in enrollments on course.Id equals enrollment.CourseId into courseEnrollments
            select new
            {
                Department = department,
                Course = course,
                Enrollments = courseEnrollments
            };

        return
            from row in joinedRows
            group row by row.Department.Name
            into departmentGroup
            let allEnrollments = departmentGroup.SelectMany(row => row.Enrollments).ToList()
            let enrolledStudentIds = allEnrollments.Select(enrollment => enrollment.StudentId).Distinct()
            let bestStudentScore = students
                .Where(student => enrolledStudentIds.Contains(student.Id))
                .Select(student => student.Score)
                .DefaultIfEmpty(0)
                .Max()
            orderby departmentGroup.Key
            select new DepartmentReportRow(
                departmentGroup.Key,
                departmentGroup.Select(row => row.Course.Id).Distinct().Count(),
                allEnrollments.Count,
                allEnrollments.Count == 0 ? 0 : allEnrollments.Average(enrollment => enrollment.Grade),
                bestStudentScore,
                departmentGroup.Sum(row => row.Course.Hours));
    }
}
