class PowerSource
{
    private double _voltageVolts;
    private double _internalResistanceOhms;

    public PowerSource(double voltageVolts, double internalResistanceOhms = 0.0)
    {
        _voltageVolts = voltageVolts;
        _internalResistanceOhms = internalResistanceOhms;
    }

    public double GetVoltage()
    {
        return _voltageVolts;
    }

    public double GetInternalResistance()
    {
        return _internalResistanceOhms;
    }
}