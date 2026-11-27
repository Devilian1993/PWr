using System;

namespace L6
{
    public static class Zadanie6
    {
        public static void Run()
        {
            Console.WriteLine("\n=== ZADANIE 6 ===");

            var wynik = CountMyTypes(2, 3, 4.5, -1.2, 0.0, "Programowanie", "Kod", true, 'A', 10, "C# .NET");

            Console.WriteLine($"Parzyste liczby int:       {wynik.EvenInts}");
            Console.WriteLine($"Dodatnie liczby double:    {wynik.PositiveDoubles}");
            Console.WriteLine($"Napisy >= 5 znaków:        {wynik.LongStrings}");
            Console.WriteLine($"Pozostałe elementy:        {wynik.Others}");
        }

        private static (int EvenInts, int PositiveDoubles, int LongStrings, int Others) CountMyTypes(params object?[] elements)
        {
            int evenInts = 0;
            int positiveDoubles = 0;
            int longStrings = 0;
            int others = 0;

            foreach (var item in elements)
            {
                switch (item)
                {
                    case int n when n % 2 == 0:
                        evenInts++;
                        break;

                    case double d when d > 0:
                        positiveDoubles++;
                        break;

                    case string s when s.Length >= 5:
                        longStrings++;
                        break;

                    default:
                        others++;
                        break;
                }
            }

            return (evenInts, positiveDoubles, longStrings, others);
        }
    }
}