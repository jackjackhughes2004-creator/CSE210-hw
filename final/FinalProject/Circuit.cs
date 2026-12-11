using System;

class Circuit
{
    private string _title;
    private PowerSource _source;
    private CircuitGroup _rootGroup;

    public Circuit(string title, PowerSource source, CircuitGroup rootGroup)
    {
        _title = title;
        _source = source;
        _rootGroup = rootGroup;
    }

    public double GetEquivalentResistance()
    {
        return _source.GetInternalResistance() + _rootGroup.GetTotalResistance();
    }

    public double GetCurrentAmps()
    {
        double totalResistance = GetEquivalentResistance();

        if (totalResistance == 0.0 || double.IsPositiveInfinity(totalResistance))
        {
            return 0.0;
        }

        return _source.GetVoltage() / totalResistance;
    }

    public double GetTotalPowerWatts()
    {
        return _source.GetVoltage() * GetCurrentAmps();
    }

    public void AddComponent(Component component)
    {
        _rootGroup.AddComponent(component);
    }

    public void PrintComponents(double currentAmps)
    {
        _rootGroup.PrintComponents(currentAmps);
    }
}