using System.Numerics;

class Capacitor : Component
{
    private double _capacitanceFarads;

    public Capacitor(string id, string name, double capacitanceFarads)
    : base(id, name, capacitanceFarads)
    {
        _capacitanceFarads = capacitanceFarads;
    }

    public override double GetImpedance()
    {
        return double.PositiveInfinity;

    }

}