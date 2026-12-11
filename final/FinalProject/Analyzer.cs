using System;

class Analyzer
{
    private Circuit _currentCircuit;
    private bool _isRunning;

    public Analyzer()
    {
        _isRunning = true;
    }

    public void Run()
    {
        while (_isRunning)
        {
            int choice = ReadChoice("DC Circuit Analyzer", new[]
            {
                "Configure Power Source & Circuit",
                "Add Component to Circuit",
                "Print Circuit Analysis Report",
                "Exit"
            });

            switch (choice)
            {
                case 1:
                    ConfigureCircuit();
                    break;
                case 2:
                    AddComponentMenu();
                    break;
                case 3:
                    PrintAnalysisReport();
                    break;
                case 4:
                    _isRunning = false;
                    break;
            }
        }
    }

    private void ConfigureCircuit()
    {
        Console.Write("Circuit title: ");
        string title = Console.ReadLine() ?? "Untitled DC Circuit";

        Console.Write("Source voltage (V): ");
        double voltage = ReadPositiveOrZeroDouble();

        Console.Write("Internal resistance (Ohms, 0 if none): ");
        double internalResistance = ReadPositiveOrZeroDouble();

        int topologyChoice = ReadChoice("Root Group Connection", new[]
        {
            "Series",
            "Parallel"
        });
        bool isSeries = topologyChoice == 1;

        PowerSource source = new PowerSource(voltage, internalResistance);
        CircuitGroup rootGroup = new CircuitGroup("Main Group", isSeries);
        _currentCircuit = new Circuit(title, source, rootGroup);

        Console.WriteLine("Circuit configured.");
    }

    private void AddComponentMenu()
    {
        if (_currentCircuit == null)
        {
            Console.WriteLine("Configure a circuit first.");
            return;
        }

        int partChoice = ReadChoice("Select Component Type", new[]
        {
            "Resistor (Ohms)",
            "Capacitor (Farads)",
            "Inductor (Henries)"
        });

        Console.Write("Component ID (e.g., R1): ");
        string id = Console.ReadLine() ?? "C_ID";

        Console.Write("Component name: ");
        string name = Console.ReadLine() ?? "Component";

        Console.Write("Nominal value (in base SI units: Ohms, F, or H): ");
        double value = ReadPositiveOrZeroDouble();

        Component component = partChoice switch
        {
            1 => new Resistor(id, name, value),
            2 => new Capacitor(id, name, value),
            3 => new Inductor(id, name, value),
            _ => null
        };

        if (component != null)
        {
            _currentCircuit.AddComponent(component);
            Console.WriteLine($"Added {name} ({id}).");
        }
    }

    private void PrintAnalysisReport()
    {
        if (_currentCircuit == null)
        {
            Console.WriteLine("No circuit configured yet.");
            return;
        }

        double req = _currentCircuit.GetEquivalentResistance();
        double current = _currentCircuit.GetCurrentAmps();
        double power = _currentCircuit.GetTotalPowerWatts();

        Console.WriteLine("\n--- Circuit Analysis Report ---");
        Console.WriteLine($"Equivalent Resistance: {req} Ohms");
        Console.WriteLine($"Source Current:        {current} A");
        Console.WriteLine($"Total Power:           {power} W\n");

        _currentCircuit.PrintComponents(current);
        Console.WriteLine();
    }

    private int ReadChoice(string title, string[] options)
    {
        while (true)
        {
            Console.WriteLine($"\n--- {title} ---");
            for (int i = 0; i < options.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {options[i]}");
            }
            Console.Write($"Choose (1-{options.Length}): ");

            string input = Console.ReadLine();
            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= options.Length)
            {
                return choice;
            }

            Console.WriteLine("Invalid selection. Try again.");
        }
    }

    private double ReadPositiveOrZeroDouble()
    {
        while (true)
        {
            string input = Console.ReadLine();
            if (double.TryParse(input, out double result) && !double.IsNaN(result) && result >= 0.0)
            {
                return result;
            }
            Console.Write("Enter a valid non-negative number: ");
        }
    }
}