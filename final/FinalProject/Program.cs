using System;
using System.Numerics;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Component> parts = new List<Component>
        {
            new Resistor("R1", "Load Resistor", 100.0),
            new Capacitor("C1", "Blocking Capacitor", 10e-6),
            new Inductor("L1", "DC Choke", 50e-3)
        };

        double currentAmps = 0.5;

        foreach (Component part in parts)
        {
            double z = part.GetImpedance();
            double power = part.GetPowerDissipation(currentAmps);
        
            Console.WriteLine(part.Display());
            Console.WriteLine($"DC Impedance: {z} Ohms | Power @ {currentAmps} A: {power} W");
            Console.WriteLine(new string('-', 50));
        }
    }
}