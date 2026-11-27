using System;

namespace L6
{
    public static class Zadanie5
    {
        public static void Run()
        {
            Console.WriteLine("\n=== ZADANIE 5 ===");

            DrawCard("Ryszard", "Rys", 'X', 2, 20);
            Console.WriteLine();

            DrawCard("Jan Kowalski");
            Console.WriteLine();

            DrawCard("Anna Nowak", "Programista .NET");
            Console.WriteLine();

            DrawCard("Maria", borderChar: '#', minWidth: 26);
            Console.WriteLine();

            DrawCard(line2: "Architekt Systemów", line1: "Piotr Zieliński", borderWidth: 1, borderChar: '=');
        }

        private static void DrawCard(
            string line1,
            string line2 = "",
            char borderChar = '*',
            int borderWidth = 2,
            int minWidth = 20)
        {
            int maxTextLength = Math.Max(line1.Length, line2.Length);
            int totalWidth = Math.Max(minWidth, maxTextLength + 2 * borderWidth + 2);
            int innerWidth = totalWidth - 2 * borderWidth;

            string horizontalBorder = new string(borderChar, totalWidth);
            string sideBorder = new string(borderChar, borderWidth);

            string FormatLine(string text)
            {
                int totalSpaces = innerWidth - text.Length;
                int leftSpaces = totalSpaces / 2;
                int rightSpaces = totalSpaces - leftSpaces;
                return sideBorder + new string(' ', leftSpaces) + text + new string(' ', rightSpaces) + sideBorder;
            }

            for (int i = 0; i < borderWidth; i++)
                Console.WriteLine(horizontalBorder);

            Console.WriteLine(FormatLine(line1));
            Console.WriteLine(FormatLine(line2));

            for (int i = 0; i < borderWidth; i++)
                Console.WriteLine(horizontalBorder);
        }
    }
}