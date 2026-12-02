class CircuitGroup
{
    private string _name;
    private bool _isSeries;
    private List<Component> _component;

    public CircuitGroup(string name, bool isSeries)
    {
        _name = name;
        _isSeries = isSeries;
    }

    public void AddComponent(Component component)
    {
        
    }

    public double GetTotalImpedance()
    {
        
    }

    public double GetTotalResistance()
    {
        
    }


}