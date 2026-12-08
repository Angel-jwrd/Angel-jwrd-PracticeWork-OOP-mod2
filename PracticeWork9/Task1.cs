Pool children = new("Дитячий", 0.5);
Pool sport = new("Спортивний", 0.6);
ChlorinePump pump = new();
PoolTechnician technician = new("Андрій");

// Насос стоїть лише на дитячому басейні,
// технік стежить за обома басейнами одним методом.
children.ChlorineExceeded += pump.Stop;
children.ChlorineExceeded += technician.HandleChlorine;
sport.ChlorineExceeded += technician.HandleChlorine;

children.Measure(0.4);
children.Measure(0.7);
sport.Measure(0.5);
sport.Measure(0.9);

// Технік більше не стежить за спортивним басейном:
// подія виникає, але обробників у неї вже немає.
sport.ChlorineExceeded -= technician.HandleChlorine;
sport.Measure(1.1);

class Pool(string name, double maxChlorine)
{
    public string Name => name;
    public double MaxChlorine => maxChlorine;
    public double Chlorine { get; private set; }

    // Подія без даних за стандартним шаблоном .NET.
    public event EventHandler? ChlorineExceeded;

    public void Measure(double chlorine)
    {
        Chlorine = chlorine;
        Console.WriteLine($"{Name}: {Chlorine:0.0} мг/л");
        if (Chlorine > MaxChlorine)
        {
            OnChlorineExceeded(EventArgs.Empty);
        }
    }

    protected virtual void OnChlorineExceeded(EventArgs e) =>
        ChlorineExceeded?.Invoke(this, e);
}

class ChlorinePump
{
    public void Stop(object? sender, EventArgs e) =>
        Console.WriteLine("  Насос: дозування хлору зупинено");
}

class PoolTechnician(string name)
{
    // Один обробник для кількох басейнів джерело визначає sender.
    public void HandleChlorine(object? sender, EventArgs e)
    {
        if (sender is Pool pool)
        {
            Console.WriteLine(
                $"  {name}: {pool.Name}, перевищено хлор, " +
                $"норма до {pool.MaxChlorine} мг/л");
        }
    }
}