using Microsoft.AspNetCore.Mvc;

namespace L8.Controllers;

public class ToolController : Controller
{
    public IActionResult Solve(double a, double b, double c)
    {
        ViewBag.Equation = $"{a}x² + {b}x + {c} = 0";

        if (a == 0)
        {
            if (b == 0)
            {
                if (c == 0)
                {
                    ViewBag.Result = "Identity equation. Infinitely many solutions.";
                    ViewBag.CssClass = "identity-eq";
                }
                else
                {
                    ViewBag.Result = "No solutions.";
                    ViewBag.CssClass = "no-solutions";
                }
            }
            else
            {
                double x = -c / b;
                ViewBag.Result = $"One solution: x = {x:F2}";
                ViewBag.CssClass = "one-solution";
            }
        }
        else
        {
            double delta = b * b - 4 * a * c;

            if (delta > 0)
            {
                double x1 = (-b - Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b + Math.Sqrt(delta)) / (2 * a);
                ViewBag.Result = $"Two solutions: x₁ = {x1:F2}, x₂ = {x2:F2}";
                ViewBag.CssClass = "two-solutions";
            }
            else if (delta == 0)
            {
                double x0 = -b / (2 * a);
                ViewBag.Result = $"One solution: x₀ = {x0:F2}";
                ViewBag.CssClass = "one-solution";
            }
            else
            {
                ViewBag.Result = $"No solutions.";
                ViewBag.CssClass = "no-solutions";
            }
        }

        return View();
    }
}