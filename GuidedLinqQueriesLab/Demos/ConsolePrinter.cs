using GuidedLinqQueriesLab.Models;

namespace GuidedLinqQueriesLab.Demos;

internal static class ConsolePrinter
{
    public static void Header(string title)
    {
        Console.WriteLine(title);
        Console.WriteLine(new string('-', title.Length));
    }

    public static void Students(IEnumerable<Student> students)
    {
        foreach (var student in students)
        {
            Console.WriteLine($"{student.FullName,-20} {student.Country,-15} Score: {student.Score,3} Active: {student.IsActive}");
        }
    }

    public static void Courses(IEnumerable<Course> courses)
    {
        foreach (var course in courses)
        {
            Console.WriteLine($"{course.Title,-24} Hours: {course.Hours,2} Level: {course.Level}");
        }
    }

    public static void Blank() => Console.WriteLine();
}
