using System.Reflection;

namespace L7.Zadania;

public static class Zadanie4
{
    public static void Run(string fullClassName)
    {
        Console.WriteLine("\n=== ZADANIE 4: Refleksja (tworzenie obiektów i Invoke) ===");

        Type targetType = Type.GetType(fullClassName)
                          ?? throw new InvalidOperationException($"Nie znaleziono typu: {fullClassName}");

        object instance1 = CreateInstanceByType(targetType);
        object instance2 = CreateInstanceByType(targetType, "Instance 2", 10);

        Console.WriteLine($"  Obiekt 1 (typ: {instance1.GetType().Name}): {instance1}");
        Console.WriteLine($"  Obiekt 2 (typ: {instance2.GetType().Name}): {instance2}");

        object? result = InvokeMethod(instance2, "ComputeScore", [4.5, 3]);

        Console.WriteLine($"  Wynik wywołania metody (typ: {result?.GetType().Name}): {result}");
    }

    private static object CreateInstanceByType(Type type, params object[] constructorArgs) =>
        Activator.CreateInstance(type, constructorArgs)
        ?? throw new InvalidOperationException($"Nie udało się utworzyć instancji typu {type.FullName}.");

    private static object? InvokeMethod(object targetInstance, string methodName, object[] parameters)
    {
        var type = targetInstance.GetType();
        var method = type.GetMethod(methodName)
                            ?? throw new MissingMethodException(type.FullName, methodName);

        return method.Invoke(targetInstance, parameters);
    }
}