using GuidedLinqQueriesLab.Data;
using GuidedLinqQueriesLab.Dtos;
using GuidedLinqQueriesLab.Models;
using GuidedLinqQueriesLab.Services;

namespace GuidedLinqQueriesLab.Demos;

public static class BasicQueryAnatomyDemo
{
    public static void Run()
    {
        var students = SampleData.GetStudents();

        // from creates the range variable, where filters the data, and select shapes the output.
        var querySyntax =
            from student in students
            where student.Score >= 80
            select student;

        ConsolePrinter.Header("Query syntax: score >= 80");
        ConsolePrinter.Students(querySyntax);

        // The method syntax version uses Where and Select to express the same query.
        var methodSyntax = students
            .Where(student => student.Score >= 80)
            .Select(student => student);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Method syntax: score >= 80");
        ConsolePrinter.Students(methodSyntax);
    }
}

public static class FilteringDemo
{
    public static void Run()
    {
        var students = SampleData.GetStudents();
        var courses = SampleData.GetCourses();

        ConsolePrinter.Header("Students with score greater than 90");
        ConsolePrinter.Students(from student in students where student.Score > 90 select student);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Students from Spain");
        ConsolePrinter.Students(from student in students where student.Country == "Spain" select student);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Students enrolled after 2022");
        ConsolePrinter.Students(from student in students where student.EnrollmentYear > 2022 select student);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Courses with more than 20 hours");
        ConsolePrinter.Courses(from course in courses where course.Hours > 20 select course);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Students whose name starts with M");
        ConsolePrinter.Students(from student in students where student.FirstName.StartsWith('M') select student);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Active students");
        ConsolePrinter.Students(from student in students where student.IsActive select student);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Multiple where clauses: active Spanish students with score >= 80");
        var layeredQuery =
            from student in students
            where student.IsActive
            where student.Country == "Spain"
            where student.Score >= 80
            select student;
        ConsolePrinter.Students(layeredQuery);
    }
}

public static class LayeredFilteringDemo
{
    public static void Run()
    {
        var students = SampleData.GetStudents();
        var courses = SampleData.GetCourses();
        var enrollments = SampleData.GetEnrollments();

        ConsolePrinter.Header("Multiple where clauses: score above 80 and from Spain");
        ConsolePrinter.Students(from student in students where student.Score > 80 where student.Country == "Spain" select student);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("One where clause with &&");
        ConsolePrinter.Students(from student in students where student.Score > 80 && student.Country == "Spain" select student);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("One where clause with ||");
        ConsolePrinter.Students(from student in students where student.Score > 90 || HasAdvancedEnrollment(student, enrollments, courses) select student);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Parentheses for complex boolean logic");
        ConsolePrinter.Students(from student in students where student.IsActive && (student.Country == "Spain" || student.Score >= 90) select student);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Technology courses with more than 30 hours");
        ConsolePrinter.Courses(from course in courses where course.DepartmentId == 1 && course.Hours > 30 select course);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Complex conditions are clearer when extracted");
        ConsolePrinter.Students(from student in students where IsHighPriorityStudent(student, enrollments, courses) select student);
    }

    private static bool HasAdvancedEnrollment(Student student, IEnumerable<Enrollment> enrollments, IEnumerable<Course> courses) =>
        enrollments.Any(enrollment => enrollment.StudentId == student.Id &&
            courses.Any(course => course.Id == enrollment.CourseId && course.Level == "Advanced"));

    private static bool IsHighPriorityStudent(Student student, IEnumerable<Enrollment> enrollments, IEnumerable<Course> courses) =>
        student.IsActive && student.Score >= 80 && (student.Country == "Spain" || HasAdvancedEnrollment(student, enrollments, courses));
}

public static class OrderingDemo
{
    public static void Run()
    {
        var students = SampleData.GetStudents();

        ConsolePrinter.Header("orderby LastName ascending");
        ConsolePrinter.Students(from student in students orderby student.LastName ascending select student);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("orderby Score descending");
        ConsolePrinter.Students(from student in students orderby student.Score descending select student);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("orderby Country, LastName");
        ConsolePrinter.Students(from student in students orderby student.Country, student.LastName select student);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Method syntax: OrderBy, ThenByDescending");
        ConsolePrinter.Students(students.OrderBy(student => student.Country).ThenByDescending(student => student.Score));
    }
}

public static class GroupingDemo
{
    public static void Run()
    {
        var students = SampleData.GetStudents();
        var courses = SampleData.GetCourses();
        var enrollments = SampleData.GetEnrollments();

        PrintGroups("Students by country", from student in students group student by student.Country, student => student.FullName);
        PrintGroups("Courses by department id", from course in courses group course by course.DepartmentId, course => course.Title);
        PrintGroups("Enrollments by course id", from enrollment in enrollments group enrollment by enrollment.CourseId, enrollment => $"Student {enrollment.StudentId}: {enrollment.Grade}");

        var scoreBands =
            from student in students
            group student by student.Score >= 90 ? "Excellent" : student.Score >= 75 ? "Good" : "Needs Improvement";

        PrintGroups("Students by score band", scoreBands, student => $"{student.FullName} ({student.Score})");
    }

    private static void PrintGroups<T>(string title, IEnumerable<IGrouping<string, T>> groups, Func<T, string> describe)
    {
        ConsolePrinter.Blank();
        ConsolePrinter.Header(title);
        foreach (var group in groups)
        {
            Console.WriteLine($"{group.Key}: {group.Count()} item(s)");
            foreach (var item in group)
            {
                Console.WriteLine($"  - {describe(item)}");
            }
        }
    }

    private static void PrintGroups<T>(string title, IEnumerable<IGrouping<int, T>> groups, Func<T, string> describe)
    {
        ConsolePrinter.Blank();
        ConsolePrinter.Header(title);
        foreach (var group in groups)
        {
            Console.WriteLine($"Key {group.Key}: {group.Count()} item(s)");
            foreach (var item in group)
            {
                Console.WriteLine($"  - {describe(item)}");
            }
        }
    }
}

public static class LetKeywordDemo
{
    public static void Run()
    {
        var students = SampleData.GetStudents();
        var courses = SampleData.GetCourses();
        var enrollments = SampleData.GetEnrollments();

        // let stores intermediate values so the same calculation is not repeated.
        var query =
            from student in students
            let fullName = student.FirstName + " " + student.LastName
            let status = student.Score >= 70 ? "Passed" : "Failed"
            let studentEnrollments = enrollments.Where(enrollment => enrollment.StudentId == student.Id)
            let averageGrade = studentEnrollments.Any() ? studentEnrollments.Average(enrollment => enrollment.Grade) : 0
            let totalHours = studentEnrollments.Join(courses, enrollment => enrollment.CourseId, course => course.Id, (_, course) => course.Hours).Sum()
            let label = student.Score >= 90 ? "Excellent" : student.Score >= 75 ? "Good" : "Needs Practice"
            select new { fullName, status, averageGrade, totalHours, label };

        ConsolePrinter.Header("let keyword examples");
        foreach (var row in query)
        {
            Console.WriteLine($"{row.fullName,-20} {row.status,-7} Avg grade: {row.averageGrade,5:F1} Hours: {row.totalHours,2} {row.label}");
        }
    }
}

public static class ProjectionDemo
{
    public static void Run()
    {
        var students = SampleData.GetStudents();
        var courses = SampleData.GetCourses();

        ConsolePrinter.Header("Only student names");
        foreach (var name in from student in students select student.FullName) Console.WriteLine(name);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Anonymous student rows");
        foreach (var row in from student in students select new { student.FullName, student.Country, Status = student.Score >= 70 ? "Passed" : "Failed" })
        {
            Console.WriteLine($"{row.FullName,-20} {row.Country,-15} {row.Status}");
        }

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Named DTO projection");
        var reportRows = students.Select(student => new StudentReportRow(student.FullName, student.Country, student.Score, student.Score >= 70 ? "Passed" : "Failed"));
        foreach (var row in reportRows) Console.WriteLine($"{row.FullName,-20} {row.Country,-15} {row.Score,3} {row.Status}");

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Course title and department id");
        foreach (var row in courses.Select(course => new { course.Title, course.DepartmentId })) Console.WriteLine($"{row.Title,-24} Department: {row.DepartmentId}");
    }
}

public static class JoinDemo
{
    public static void Run()
    {
        var students = SampleData.GetStudents();
        var courses = SampleData.GetCourses();
        var enrollments = SampleData.GetEnrollments();
        var instructors = SampleData.GetInstructors();
        var departments = SampleData.GetDepartments();

        ConsolePrinter.Header("Students joined with enrollments");
        foreach (var row in from student in students join enrollment in enrollments on student.Id equals enrollment.StudentId select new { student.FullName, enrollment.CourseId, enrollment.Grade })
        {
            Console.WriteLine($"{row.FullName,-20} Course: {row.CourseId} Grade: {row.Grade}");
        }

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Full enrollment report using query syntax");
        foreach (var row in BuildFullRows(students, courses, enrollments, instructors, departments))
        {
            Console.WriteLine($"{row.StudentName,-20} {row.CourseTitle,-22} {row.DepartmentName,-11} {row.InstructorName,-18} {row.Grade}");
        }

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Equivalent method syntax Join");
        var methodJoin = enrollments
            .Join(students, enrollment => enrollment.StudentId, student => student.Id, (enrollment, student) => new { enrollment, student })
            .Join(courses, row => row.enrollment.CourseId, course => course.Id, (row, course) => new { row.student, row.enrollment, course });
        foreach (var row in methodJoin) Console.WriteLine($"{row.student.FullName,-20} {row.course.Title,-22} {row.enrollment.Grade}");
    }

    private static IEnumerable<StudentCourseReportRow> BuildFullRows(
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
        select new StudentCourseReportRow(student.FullName, course.Title, department.Name, instructor.FullName, enrollment.Grade);
}

public static class EnrollmentReportDemo
{
    public static void Run()
    {
        var report = LinqQueries.BuildEnrollmentReport(
            SampleData.GetStudents(),
            SampleData.GetCourses(),
            SampleData.GetEnrollments(),
            SampleData.GetInstructors(),
            SampleData.GetDepartments());

        ConsolePrinter.Header("Enrollment report");
        Console.WriteLine($"{"Student",-20} {"Country",-15} {"Course",-22} {"Department",-11} {"Instructor",-18} {"Grade",5} Status");
        foreach (var row in report)
        {
            Console.WriteLine($"{row.StudentName,-20} {row.Country,-15} {row.CourseTitle,-22} {row.DepartmentName,-11} {row.InstructorName,-18} {row.Grade,5} {row.Status}");
        }
    }
}

public static class DeferredExecutionDemo
{
    public static void Run()
    {
        var students = SampleData.GetStudents();

        // Defining a query is not the same as executing it.
        var deferredQuery = from student in students where student.Score >= 80 select student;
        students.Add(new Student { Id = 99, FirstName = "Deferred", LastName = "Student", Country = "Spain", Score = 90, EnrollmentYear = 2025, IsActive = true });

        ConsolePrinter.Header("Deferred execution: foreach executes the query");
        ConsolePrinter.Students(deferredQuery);

        var immediateList = (from student in students where student.Score >= 80 select student).ToList();
        students.Add(new Student { Id = 100, FirstName = "Immediate", LastName = "Student", Country = "Spain", Score = 95, EnrollmentYear = 2025, IsActive = true });

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Immediate execution: ToList materializes the result");
        ConsolePrinter.Students(immediateList);
        Console.WriteLine("\nCount(), First(), Any(), and ToArray() also trigger execution.");
    }
}

public static class QueryRefinementDemo
{
    public static void Run()
    {
        var students = SampleData.GetStudents();

        Print("Version 1: all students", from student in students select student);
        Print("Version 2: active students", from student in students where student.IsActive select student);
        Print("Version 3: active students with score >= 80", from student in students where student.IsActive where student.Score >= 80 select student);
        Print("Version 4: ordered by score descending", from student in students where student.IsActive where student.Score >= 80 orderby student.Score descending select student);

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Version 5-7: projection, let, and ToList");
        var finalRows = (
            from student in students
            where student.IsActive
            where student.Score >= 80
            let label = student.Score >= 90 ? "Excellent" : "Strong"
            orderby student.Score descending
            select new { student.FullName, student.Score, label }).ToList();
        foreach (var row in finalRows) Console.WriteLine($"{row.FullName,-20} {row.Score,3} {row.label}");
    }

    private static void Print(string title, IEnumerable<Student> students)
    {
        ConsolePrinter.Blank();
        ConsolePrinter.Header(title);
        ConsolePrinter.Students(students);
    }
}

public static class QuerySyntaxVsMethodSyntaxDemo
{
    public static void Run()
    {
        var students = SampleData.GetStudents();
        var enrollments = SampleData.GetEnrollments();

        ConsolePrinter.Header("Filtering");
        Console.WriteLine($"Query: {(from student in students where student.Score >= 90 select student).Count()}");
        Console.WriteLine($"Method: {students.Where(student => student.Score >= 90).Count()}");

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Ordering and projection");
        foreach (var name in (from student in students orderby student.Score descending select student.FullName).Take(3)) Console.WriteLine($"Query: {name}");
        foreach (var name in students.OrderByDescending(student => student.Score).Select(student => student.FullName).Take(3)) Console.WriteLine($"Method: {name}");

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Grouping");
        Console.WriteLine($"Query groups: {(from student in students group student by student.Country).Count()}");
        Console.WriteLine($"Method groups: {students.GroupBy(student => student.Country).Count()}");

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Joining, counting, average, max");
        Console.WriteLine($"Query join count: {(from student in students join enrollment in enrollments on student.Id equals enrollment.StudentId select student).Count()}");
        Console.WriteLine($"Method join count: {students.Join(enrollments, student => student.Id, enrollment => enrollment.StudentId, (student, _) => student).Count()}");
        Console.WriteLine($"Average score: {students.Average(student => student.Score):F1}");
        Console.WriteLine($"Maximum score: {students.Max(student => student.Score)}");
    }
}

public static class AggregationDemo
{
    public static void Run()
    {
        var students = SampleData.GetStudents();
        var courses = SampleData.GetCourses();
        var enrollments = SampleData.GetEnrollments();

        ConsolePrinter.Header("Immediate aggregation operators");
        Console.WriteLine($"Students: {students.Count()}");
        Console.WriteLine($"Active students: {students.Count(student => student.IsActive)}");
        Console.WriteLine($"Average score: {students.Average(student => student.Score):F1}");
        Console.WriteLine($"Highest score: {students.Max(student => student.Score)}");
        Console.WriteLine($"Lowest score: {students.Min(student => student.Score)}");
        Console.WriteLine($"Total course hours: {courses.Sum(course => course.Hours)}");
        Console.WriteLine($"Any failed grades: {enrollments.Any(enrollment => enrollment.Grade < 70)}");
        Console.WriteLine($"All active students have enrollments: {students.Where(student => student.IsActive).All(student => enrollments.Any(enrollment => enrollment.StudentId == student.Id))}");

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Average grade by course");
        foreach (var row in LinqQueries.AverageGradeByCourse(courses, enrollments))
        {
            Console.WriteLine($"{row.Course.Title,-24} {row.AverageGrade:F1}");
        }

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Total enrolled hours by student");
        foreach (var student in students)
        {
            var hours = enrollments
                .Where(enrollment => enrollment.StudentId == student.Id)
                .Join(courses, enrollment => enrollment.CourseId, course => course.Id, (_, course) => course.Hours)
                .Sum();
            Console.WriteLine($"{student.FullName,-20} {hours,3} hours");
        }
    }
}

public static class GroupedReportDemo
{
    public static void Run()
    {
        var report = LinqQueries.BuildDepartmentReport(
            SampleData.GetStudents(),
            SampleData.GetCourses(),
            SampleData.GetEnrollments(),
            SampleData.GetDepartments());

        ConsolePrinter.Header("Department grouped report");
        foreach (var row in report)
        {
            Console.WriteLine($"{row.DepartmentName,-11} Courses: {row.CourseCount} Enrollments: {row.EnrollmentCount,2} Avg grade: {row.AverageGrade,5:F1} Best score: {row.BestStudentScore,3} Hours: {row.TotalCourseHours}");
        }
    }
}

public static class LinqRefactoringDemo
{
    public static void Run()
    {
        var students = SampleData.GetStudents();
        var enrollments = SampleData.GetEnrollments();

        ConsolePrinter.Header("Messy query");
        var messy = students.Where(s => s.IsActive && s.Score >= 75).OrderByDescending(s => s.Score).GroupBy(s => s.Country).Select(g => new { Country = g.Key, Count = g.Count(), Average = g.Average(s => s.Score), Top = g.First().FullName });
        foreach (var row in messy) Console.WriteLine($"{row.Country,-15} {row.Count} {row.Average:F1} {row.Top}");

        ConsolePrinter.Blank();
        ConsolePrinter.Header("Refactored query");
        var eligibleStudents =
            from student in students
            where student.IsActive
            where student.Score >= 75
            orderby student.Score descending
            select student;

        var readableReport =
            from student in eligibleStudents
            group student by student.Country
            into countryGroup
            let studentCount = countryGroup.Count()
            let averageScore = countryGroup.Average(student => student.Score)
            let topStudent = countryGroup.OrderByDescending(student => student.Score).First()
            select new StudentReportRow(topStudent.FullName, countryGroup.Key, (int)Math.Round(averageScore), $"Students: {studentCount}");

        foreach (var row in readableReport) Console.WriteLine($"{row.Country,-15} Avg: {row.Score,3} Top: {row.FullName,-20} {row.Status}");

        Console.WriteLine($"\nHelper example: active students with enrollments = {students.Count(student => student.IsActive && HasEnrollment(student, enrollments))}");
    }

    private static bool HasEnrollment(Student student, IEnumerable<Enrollment> enrollments) =>
        enrollments.Any(enrollment => enrollment.StudentId == student.Id);
}

public static class DynamicQueryCompositionDemo
{
    public static void Run()
    {
        var results = LinqQueries.ComposeStudentQuery(
            SampleData.GetStudents(),
            onlyActive: true,
            minimumScore: 80,
            countryFilter: null,
            nameSearchText: null,
            orderByScoreDescending: true);

        ConsolePrinter.Header("Dynamically composed query");
        ConsolePrinter.Students(results);
        Console.WriteLine("\nThe query is composed step by step and materialized once with ToList().");
    }
}

public static class StudentChallenges
{
    public static void Run()
    {
        ConsolePrinter.Header("Student challenges");
        var challenges = new[]
        {
            "Students with score above the class average",
            "Courses with no enrollments",
            "Students enrolled in more than one course",
            "The best-performing student per country",
            "Average grade per department",
            "Instructors teaching more than one course",
            "Students who failed at least one course",
            "The top 3 courses by number of enrollments",
            "Students whose total enrolled course hours exceed 40",
            "Departments with an average grade above 85"
        };

        for (var i = 0; i < challenges.Length; i++) Console.WriteLine($"{i + 1}. {challenges[i]}");
    }

    public static void ShowSolutions()
    {
        var students = SampleData.GetStudents();
        var courses = SampleData.GetCourses();
        var enrollments = SampleData.GetEnrollments();
        var instructors = SampleData.GetInstructors();
        var departments = SampleData.GetDepartments();

        ConsolePrinter.Header("Challenge solutions");

        var averageScore = students.Average(student => student.Score);
        Console.WriteLine("1. Above average: " + string.Join(", ", students.Where(student => student.Score > averageScore).Select(student => student.FullName)));

        Console.WriteLine("2. Courses with no enrollments: " + string.Join(", ", LinqQueries.CoursesWithNoEnrollments(courses, enrollments).Select(course => course.Title)));

        Console.WriteLine("3. Students in more than one course: " + string.Join(", ",
            from student in students
            join enrollment in enrollments on student.Id equals enrollment.StudentId
            group enrollment by student.FullName into studentGroup
            where studentGroup.Count() > 1
            select studentGroup.Key));

        Console.WriteLine("4. Best student per country: " + string.Join("; ",
            from student in students
            group student by student.Country into countryGroup
            let best = countryGroup.OrderByDescending(student => student.Score).First()
            select $"{countryGroup.Key}: {best.FullName}"));

        Console.WriteLine("5. Average grade per department: " + string.Join("; ",
            from department in departments
            join course in courses on department.Id equals course.DepartmentId
            join enrollment in enrollments on course.Id equals enrollment.CourseId
            group enrollment by department.Name into departmentGroup
            select $"{departmentGroup.Key}: {departmentGroup.Average(enrollment => enrollment.Grade):F1}"));

        Console.WriteLine("6. Instructors teaching more than one course: " + string.Join(", ",
            from instructor in instructors
            join course in courses on instructor.Id equals course.InstructorId
            group course by instructor.FullName into instructorGroup
            where instructorGroup.Count() > 1
            select instructorGroup.Key));

        Console.WriteLine("7. Students who failed at least one course: " + string.Join(", ",
            from student in students
            join enrollment in enrollments on student.Id equals enrollment.StudentId
            where enrollment.Grade < 70
            select student.FullName));

        Console.WriteLine("8. Top 3 courses by enrollments: " + string.Join(", ",
            (from course in courses
             join enrollment in enrollments on course.Id equals enrollment.CourseId into courseEnrollments
             orderby courseEnrollments.Count() descending
             select $"{course.Title} ({courseEnrollments.Count()})").Take(3)));

        Console.WriteLine("9. Students with more than 40 enrolled hours: " + string.Join(", ",
            from student in students
            let totalHours = enrollments
                .Where(enrollment => enrollment.StudentId == student.Id)
                .Join(courses, enrollment => enrollment.CourseId, course => course.Id, (_, course) => course.Hours)
                .Sum()
            where totalHours > 40
            select $"{student.FullName} ({totalHours})"));

        Console.WriteLine("10. Departments with average grade above 85: " + string.Join(", ",
            from department in departments
            join course in courses on department.Id equals course.DepartmentId
            join enrollment in enrollments on course.Id equals enrollment.CourseId
            group enrollment by department.Name into departmentGroup
            where departmentGroup.Average(enrollment => enrollment.Grade) > 85
            select departmentGroup.Key));
    }
}
