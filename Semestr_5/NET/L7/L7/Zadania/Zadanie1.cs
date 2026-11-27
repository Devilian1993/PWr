using L7.Models;

namespace L7.Zadania;

public static class Zadanie1
{
    public static void Run(IEnumerable<StudentWithTopics> students, int batchSize)
    {
        Console.WriteLine($"=== ZADANIE 1: Grupy po n={batchSize} studentów ===");

        int batchIndex = 1;
        foreach (var batch in GroupStudentsInBatches(students, batchSize))
        {
            Console.WriteLine($"Grupa {batchIndex++}:");
            foreach (var s in batch)
            {
                Console.WriteLine($"  - {s.LastName} {s.FirstName} (indeks: {s.IndexNumber})");
            }
        }
    }

    private static IEnumerable<StudentWithTopics[]> GroupStudentsInBatches(
        IEnumerable<StudentWithTopics> source, int n)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(n);

        return source
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.IndexNumber)
            .Chunk(n);
    }
}