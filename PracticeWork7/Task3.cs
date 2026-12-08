Hangar<Airliner> passengers = new("Пасажирський ангар");
passengers.Add(new("UR-PSA", 2012, 32000, 180));
passengers.Add(new("UR-PSB", 2018, 15200, 150));
passengers.Add(new("UR-PSC", 2009, 41000, 220));
passengers.Add(new("UR-PSD", 2016, 11800, 160));

CargoHangar cargo = new("Вантажний ангар");
cargo.Add(new("UR-CGA", 2005, 52000, 45.5));
cargo.Add(new("UR-CGB", 2014, 23800, 28.0));
cargo.Add(new("UR-CGC", 2019, 9600, 60.0));

// Один метод звіту для ангарів пасажирських і вантажних літаків.
Report(passengers);
Report(cargo);
Console.WriteLine($"Загальна вантажопідйомність: {cargo.TotalPayload:0.#} т");

// Завдяки out T сюди підходить і IReadOnlyHangar<Airliner>.
static void Report(IReadOnlyHangar<Aircraft> hangar)
{
    Console.WriteLine($"{hangar.Name}: літаків {hangar.Count}, "
        + $"наліт {hangar.TotalHours} год");
    for (int i = 0; i < hangar.Count; i++)
    {
        Console.WriteLine($"  {hangar[i]}");
    }
}

// T тільки повертається, тож out T дозволено, це дає коваріантність.
interface IReadOnlyHangar<out T> where T : Aircraft
{
    string Name { get; }
    int Count { get; }
    int TotalHours { get; }
    T this[int index] { get; }
}

class Hangar<T>(string name) : IReadOnlyHangar<T> where T : Aircraft
{
    protected readonly List<T> items = [];

    public string Name => name;
    public int Count => items.Count;
    public int TotalHours => items.Sum(a => a.Hours);
    public T this[int index] => items[index];

    public void Add(T item) => items.Add(item);
}

// Похідний клас від закритого типу Hangar<CargoPlane>.
class CargoHangar(string name) : Hangar<CargoPlane>(name)
{
    public double TotalPayload => items.Sum(c => c.PayloadTons);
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