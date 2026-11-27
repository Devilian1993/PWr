using L7.Models;

namespace L7.Data;

public static class SampleData
{
    public static List<StudentWithTopics> GetStudents() =>
    [
        new(1, 1005, "Jan", "Kowalski", Gender.Male, 4, ["C#", "LINQ", "Bazy danych"]),
        new(2, 1002, "Anna", "Kowalska", Gender.Female, 4, ["Algorytmy", "C#", "AI"]),
        new(3, 1001, "Piotr", "Kowalski", Gender.Male, 2, ["C#", "Sieci komputerowe"]),
        new(4, 1008, "Maria", "Nowak", Gender.Female, 6, ["LINQ", "AI", "Chmura"]),
        new(5, 1003, "Katarzyna", "Zielińska", Gender.Female, 4, ["C#", "Bazy danych", "LINQ"]),
        new(6, 1007, "Tomasz", "Wiśniewski", Gender.Male, 6, ["AI", "C#", "Chmura"]),
        new(7, 1004, "Ewa", "Wójcik", Gender.Female, 2, ["Algorytmy", "Bazy danych"])
    ];

    public static List<Topic> GetPredefinedTopics() =>
    [
        new(1, "C#"),
        new(2, "LINQ"),
        new(3, "Bazy danych"),
        new(4, "Algorytmy"),
        new(5, "AI"),
        new(6, "Sieci komputerowe"),
        new(7, "Chmura")
    ];
}