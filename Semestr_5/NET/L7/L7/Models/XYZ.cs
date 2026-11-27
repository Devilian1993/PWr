namespace L7.Models;

public class XYZ
{
    public string Label { get; }
    public int BaseMultiplier { get; }

    public XYZ() : this("Domyślny", 1) { }

    public XYZ(string label, int baseMultiplier)
    {
        Label = label;
        BaseMultiplier = baseMultiplier;
    }

    public string ComputeScore(double weight, int bonus)
    {
        double total = (BaseMultiplier * weight) + bonus;
        return $"[{Label}] Wynik końcowy = {total:F2}";
    }

    public override string ToString() =>
        $"XYZ(Label={Label}, BaseMultiplier={BaseMultiplier})";
}