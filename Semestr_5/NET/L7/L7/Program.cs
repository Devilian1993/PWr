using L7.Data;
using L7.Zadania;

namespace L7;

public static class Program
{
    public static void Main()
    {
        var students = SampleData.GetStudents();
        var predefinedTopics = SampleData.GetPredefinedTopics();

        Zadanie1.Run(students, batchSize: 3);
        Zadanie2.Run(students);
        Zadanie3.Run(students, predefinedTopics);
        Zadanie4.Run("L7.Models.XYZ");
    }
}