using System.Numerics;

class Inductor : Component
{
    private double _inductanceHenries;

    public Inductor(string id, string name, double inductanceHenries)
    : base(id, name, inductanceHenries)
    {
        _inductanceHenries = inductanceHenries;
    }

    public override double GetImpedance()
    {
        return 0.0;
    }

}