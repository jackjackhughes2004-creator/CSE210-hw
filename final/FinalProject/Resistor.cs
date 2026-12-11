using System.Numerics;

class Resistor : Component
{
    private double _resistanceOhms;

    public Resistor(string id, string name, double resistanceOhms)
    : base(id, name, resistanceOhms)
    {
        _resistanceOhms = resistanceOhms;
    }

    public override double GetResistance()
    {
        return _resistanceOhms;
    }

    public override double GetPowerDissipation(double currentAmps)
    {
        return currentAmps * currentAmps * _resistanceOhms;
    }

}