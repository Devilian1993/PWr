using L7.Models;

namespace L7.Zadania;

public static class Zadanie3
{
    public static void Run(
        IEnumerable<StudentWithTopics> students,
        IEnumerable<Topic> predefinedTopics)
    {
        var studentList = students.ToList();
        RunVariantA(studentList, predefinedTopics);
    }

    public static void RunVariantA(
        IEnumerable<StudentWithTopics> students,
        IEnumerable<Topic> predefinedTopics)
    {
        Console.WriteLine("\n=== ZADANIE 3a: Mapowanie z predefiniowaną listą tematów ===");

        var mappedStudents = MapStudentsToTopicIds(students, predefinedTopics);

        foreach (var s in mappedStudents)
        {
            Console.WriteLine($"  {s.FirstName} {s.LastName} -> TopicIds: [{string.Join(", ", s.TopicIds)}]");
        }
    }

    public static List<Student> MapStudentsToTopicIds(
        IEnumerable<StudentWithTopics> students,
        IEnumerable<Topic> topics)
    {
        Dictionary<string, int> lookup = topics.ToDictionary(t => t.Name, t => t.Id);

        return students
            .Select(s => new Student(
                s.Id,
                s.IndexNumber,
                s.FirstName,
                s.LastName,
                s.Gender,
                s.Semester,
                s.Topics
                    .Where(lookup.ContainsKey)
                    .Select(t => lookup[t])
                    .ToList()
            ))
            .ToList();
    }
}