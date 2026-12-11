using System.Collections.Generic;

class CircuitGroup
{
    private string _name;
    private bool _isSeries;
    private List<Component> _myComponentList;
    public CircuitGroup(string name, bool isSeries)
    {
        _name = name;
        _isSeries = isSeries;
       _myComponentList = new List<Component>();

    }

    public void AddComponent(Component component)
    {
        _myComponentList.Add(component);
    }

    public double GetTotalResistance()
    {
if (_myComponentList.Count == 0)
        {
            return 0.0;
        }

        if (_isSeries)
        {
            double total = 0.0;
            foreach (Component component in _myComponentList)
            {
                total += component.GetResistance();
            }
            return total;
        }
        else
        {
            double reciprocalSum = 0.0;

            foreach (Component component in _myComponentList)
            {
                double z = component.GetResistance();

                // Ideal DC capacitor has infinite impedance (open circuit): contributes 0 to parallel conductance.
                if (double.IsPositiveInfinity(z))
                {
                    continue;
                }

                // Ideal inductor / 0-ohm path in parallel shorts the branch to 0 ohms.
                if (z == 0.0)
                {
                    return 0.0;
                }

                reciprocalSum += 1.0 / z;
            }

            if (reciprocalSum == 0.0)
            {
                return double.PositiveInfinity;
            }

            return 1.0 / reciprocalSum;
        }
    }

    public void PrintComponents(double currentAmps)
        {
        Console.WriteLine($"Components in {_name} ({(_isSeries ? "Series" : "Parallel")}):");

        if (_myComponentList.Count == 0)
        {
            Console.WriteLine("  (none)");
            return;
        }

        foreach (Component component in _myComponentList)
        {
            double componentCurrent = _isSeries ? currentAmps : 0.0;
            double dissipation = component.GetPowerDissipation(componentCurrent);

            Console.WriteLine(component.Display());
            if (_isSeries)
            {
                Console.WriteLine($"  Power Dissipation @ {currentAmps} A: {dissipation} W");
            }
        }
    }

}