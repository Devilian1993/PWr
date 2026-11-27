using L7.Models;

namespace L7.Zadania;

public static class Zadanie2
{
    public static void Run(IEnumerable<StudentWithTopics> students)
    {
        var studentList = students.ToList();
        RunVariantA(studentList);
        RunVariantB(studentList);
    }

    public static void RunVariantA(IEnumerable<StudentWithTopics> students)
    {
        Console.WriteLine("\n=== ZADANIE 2a: Tematy wg popularności (ogółem) ===");

        foreach (var (topic, count) in GetTopicsByFrequency(students))
        {
            Console.WriteLine($"  {topic,-20} -> {count} wystąpień");
        }
    }

    public static void RunVariantB(IEnumerable<StudentWithTopics> students)
    {
        Console.WriteLine("\n=== ZADANIE 2b: Tematy wg popularności w podziale na płeć ===");

        var grouped = students
            .GroupBy(s => s.Gender)
            .Select(g => (Gender: g.Key, Topics: GetTopicsByFrequency(g).ToList()));

        foreach (var (gender, topics) in grouped)
        {
            Console.WriteLine($"Płeć: {gender}");
            foreach (var (topic, count) in topics)
            {
                Console.WriteLine($"  {topic,-20} -> {count}");
            }
        }
    }

    private static IEnumerable<(string Topic, int Count)> GetTopicsByFrequency(
        IEnumerable<StudentWithTopics> students) =>
        students
            .SelectMany(s => s.Topics)
            .GroupBy(topic => topic)
            .Select(g => (Topic: g.Key, Count: g.Count()))
            .OrderByDescending(x => x.Count);
}