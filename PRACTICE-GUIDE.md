# Guided LINQ Queries Lab

This lab is a step-by-step console practice project for Lecture 112: Guided Examples for Writing LINQ Queries in C#.

## Learning Flow

1. Start with `SampleData` and notice that every LINQ query begins with a data source.
2. Study `BasicQueryAnatomyDemo` to learn `from`, `where`, and `select`.
3. Practice filtering, layered conditions, and ordering.
4. Move into grouping, `let`, projections, and joins.
5. Build reports that combine several data sources.
6. Compare query syntax and method syntax.
7. Observe deferred execution and immediate execution.
8. Refactor a messy LINQ query into readable steps.
9. Try the student challenges before opening the solution menu item.

## Project Folders

- `Models`: simple domain classes for students, courses, enrollments, instructors, and departments.
- `Data`: realistic in-memory data sources.
- `Dtos`: named projection types used by reports and examples.
- `Services`: reusable LINQ queries that are easy to unit test.
- `Demos`: guided console examples with beginner-friendly comments.
- `GuidedLinqQueriesLab.Tests`: MSTest coverage for the core query behavior.

## Running the App

```powershell
dotnet run --project .\GuidedLinqQueriesLab\GuidedLinqQueriesLab.csproj
```

## Running Tests

```powershell
dotnet test
```

The test project uses MSTest. If packages are not restored yet, run `dotnet restore` first.

## Suggested Next Exercises

1. Add a search filter for course level.
2. Create a report for inactive students.
3. Add a challenge that uses `FirstOrDefault`.
4. Add a query that uses `ToArray`.
5. Convert one query-syntax example to method syntax.
6. Add a new department and verify the grouped report still works.
