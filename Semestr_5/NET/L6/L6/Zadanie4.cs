using System;

namespace L6
{
    public static class Zadanie4
    {
        public static void Run()
        {
            Console.WriteLine("\n=== ZADANIE 4 ===");

            var osobaAnonimowa = new
            {
                Imie = "Anna",
                Nazwisko = "Nowak",
                Wiek = 28,
                Placa = 8200.00m
            };

            WyswietlDynamic(osobaAnonimowa);
            WyswietlRefleksja(osobaAnonimowa);
        }

        private static void WyswietlDynamic(dynamic dane)
        {
            Console.WriteLine($"[dynamic]   {dane.Imie} {dane.Nazwisko}, wiek: {dane.Wiek}, płaca: {dane.Placa} zł");
        }

        private static void WyswietlRefleksja<T>(T dane)
        {
            if (dane == null) return;

            var typ = dane.GetType();
            var imie = typ.GetProperty("Imie")?.GetValue(dane);
            var nazwisko = typ.GetProperty("Nazwisko")?.GetValue(dane);
            var wiek = typ.GetProperty("Wiek")?.GetValue(dane);
            var placa = typ.GetProperty("Placa")?.GetValue(dane);

            Console.WriteLine($"[refleksja] {imie} {nazwisko}, wiek: {wiek}, płaca: {placa} zł");
        }
    }
}