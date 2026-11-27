using System;

namespace L6
{
    public static class Zadanie1
    {
        public static void Run()
        {
            Console.WriteLine("=== ZADANIE 1 ===");

            (string imie, string nazwisko, int wiek, decimal placa) test = ("Jan", "Kowalski", 32, 7500.50m);
            WyswietlKrotke(test);
        }

        private static void WyswietlKrotke((string imie, string nazwisko, int wiek, decimal placa) dane)
        {
            Console.WriteLine($"1. Nazwy pól: {dane.imie} {dane.nazwisko}, wiek: {dane.wiek}, płaca: {dane.placa} zł");

            Console.WriteLine($"2. ItemX:     {dane.Item1} {dane.Item2}, wiek: {dane.Item3}, płaca: {dane.Item4} zł");

            var (imie, nazwisko, wiek, placa) = dane;
            Console.WriteLine($"3. Dekomp.:   {imie} {nazwisko}, wiek: {wiek}, płaca: {placa} zł");
        }
    }
}