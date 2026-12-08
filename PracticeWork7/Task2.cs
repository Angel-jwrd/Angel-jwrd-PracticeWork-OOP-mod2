Hangar<Airliner> passengers = new("Пасажирський ангар");
passengers.Add(new("UR-PSA", 2012, 32000, 180));
passengers.Add(new("UR-PSB", 2018, 15200, 150));
passengers.Add(new("UR-PSC", 2009, 41000, 220));
passengers.Add(new("UR-PSD", 2016, 11800, 160));

Hangar<CargoPlane> cargo = new("Вантажний ангар");
cargo.Add(new("UR-CGA", 2005, 52000, 45.5));
cargo.Add(new("UR-CGB", 2014, 23800, 28.0));
cargo.Add(new("UR-CGC", 2019, 9600, 60.0));

Console.WriteLine($"{passengers.Name}: наліт {passengers.TotalHours} год");
Console.WriteLine($"{cargo.Name}: наліт {cargo.TotalHours} год");

// MostUsed() повертає CargoPlane, тож PayloadTons доступна без приведення типу.
CargoPlane? worn = cargo.MostUsed();
Console.WriteLine($"Вантажний літак з найбільшим нальотом: {worn?.TailNumber}, "
    + $"вантажопідйомність {worn?.PayloadTons:0.#} т");

Console.WriteLine("Пасажирські літаки, випущені раніше 2015 року:");
foreach (Airliner a in passengers.BuiltBefore(2015))
{
    Console.WriteLine($"  {a}");
}

class Hangar<T>(string name) where T : Aircraft
{
    private readonly List<T> items = [];

    public string Name => name;
    public int Count => items.Count;
    public T this[int index] => items[index];

    public void Add(T item) => items.Add(item);

    public void RemoveAt(int index) => items.RemoveAt(index);

    // Обмеження дає доступ до Hours і Year будь-якого T.
    public int TotalHours => items.Sum(a => a.Hours);
    public T? MostUsed() => items.MaxBy(a => a.Hours);
    public List<T> BuiltBefore(int year) => items.FindAll(a => a.Year < year);
}

abstract record Aircraft(string TailNumber, int Year, int Hours)
{
    public sealed override string ToString() =>
        $"{TailNumber} {Year} р., наліт {Hours} год";
}

record Airliner(string TailNumber, int Year, int Hours, int Seats)
    : Aircraft(TailNumber, Year, Hours);

record CargoPlane(string TailNumber, int Year, int Hours, double PayloadTons)
    : Aircraft(TailNumber, Year, Hours);