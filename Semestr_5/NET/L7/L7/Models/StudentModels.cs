namespace L7.Models;

public enum Gender
{
    Female,
    Male
}

public record StudentWithTopics(
    int Id,
    int IndexNumber,
    string FirstName,
    string LastName,
    Gender Gender,
    int Semester,
    List<string> Topics
);

public record Topic(int Id, string Name);

public record Student(
    int Id,
    int IndexNumber,
    string FirstName,
    string LastName,
    Gender Gender,
    int Semester,
    List<int> TopicIds
);

public record StudentEntity(
    int Id,
    int IndexNumber,
    string FirstName,
    string LastName,
    Gender Gender,
    int Semester
);

public record StudentToTopic(int StudentId, int TopicId);