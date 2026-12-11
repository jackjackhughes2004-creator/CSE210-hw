using System.Numerics;

abstract class Component
{
    private string _name;
    private string _iD;
    private double _nominalValue;

    public Component(string iD, string name, double nominalValue)
    {
        _name = name;
        _iD = iD;
        _nominalValue = nominalValue;
    }

    public abstract double GetResistance();
   
    public virtual double GetPowerDissipation(double currentAmps)
    {
        return 0.0;
    }

    public virtual string Display()
    {
        return $"Name: {_name} ({_iD})\nNominal Value: {_nominalValue}";
    }

}