using Microsoft.AspNetCore.Mvc;

namespace L8.Controllers;

public class GameController : Controller
{
    private static int _n = 100; 
    private static int _randValue;
    private static int _attempts = 0;
    private static bool _isDrawn = false;
    private static readonly Random Random = new();

    public IActionResult Set(int n)
    {
        if (n <= 0)
        {
            ViewBag.TitleText = "Błąd zakresu";
            ViewBag.Message = "Zakres losowania (n) musi być liczbą większą od zera.";
            ViewBag.SubInfo = $"Aktualny zakres pozostaje bez zmian: od 0 do {_n - 1}.";
            ViewBag.CssClass = "game-error";
            return View("Result");
        }

        _n = n;
        _isDrawn = false; // Wymaga ponownego wylosowania liczby dla nowego zakresu
        _attempts = 0;

        ViewBag.TitleText = "Ustawiono zakres";
        ViewBag.Message = $"Nowy zakres losowania to liczby od 0 do {_n - 1}.";
        ViewBag.SubInfo = "Użyj adresu /Draw, aby wylosować nową liczbę.";
        ViewBag.CssClass = "game-info";

        return View("Result");
    }

    public IActionResult Draw()
    {
        _randValue = Random.Next(0, _n); // Zwraca liczbę z przedziału <0, _n - 1>
        _attempts = 0;
        _isDrawn = true;

        ViewBag.TitleText = "Wylosowano nową liczbę!";
        ViewBag.Message = $"Liczba z zakresu od 0 do {_n - 1} jest gotowa do odgadnięcia.";
        ViewBag.SubInfo = "Licznik prób został wyzerowany. Zgaduj używając /Guess,liczba.";
        ViewBag.CssClass = "game-draw";

        return View("Result");
    }

    public IActionResult Guess(int guess)
    {
        if (!_isDrawn)
        {
            ViewBag.TitleText = "Brak wylosowanej liczby";
            ViewBag.Message = "Najpierw wylosuj liczbę za pomocą adresu /Draw.";
            ViewBag.SubInfo = $"Aktualny zakres: od 0 do {_n - 1}.";
            ViewBag.CssClass = "game-error";
            return View("Result");
        }

        _attempts++;
        ViewBag.TitleText = $"Próba nr {_attempts}";

        if (guess < _randValue)
        {
            ViewBag.Message = $"Podana liczba ({guess}) jest ZA MAŁA.";
            ViewBag.SubInfo = $"Zakres: 0 – {_n - 1}. Spróbuj ponownie!";
            ViewBag.CssClass = "game-low";
        }
        else if (guess > _randValue)
        {
            ViewBag.Message = $"Podana liczba ({guess}) jest ZA DUŻA.";
            ViewBag.SubInfo = $"Zakres: 0 – {_n - 1}. Spróbuj ponownie!";
            ViewBag.CssClass = "game-high";
        }
        else
        {
            ViewBag.Message = $"BRAWO! Odgadłeś liczbę {_randValue}!";
            ViewBag.SubInfo = $"Udało się w {_attempts}. próbie. Użyj /Draw, aby zagrać ponownie.";
            ViewBag.CssClass = "game-win";
            _isDrawn = false; 
        }

        return View("Result");
    }
}