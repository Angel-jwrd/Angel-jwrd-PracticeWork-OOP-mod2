Hangar<Airliner> hangar1 = new("Ангар 1");
hangar1.Add(new("UR-PSA", 2012, 32000, 180));
hangar1.Add(new("UR-PSB", 2018, 15200, 150));
hangar1.Add(new("UR-PSC", 2009, 41000, 220));

Hangar<Airliner> hangar2 = new("Ангар 2");
hangar2.Add(new("UR-PSD", 2016, 11800, 160));

Hangar<CargoPlane> cargo = new("Вантажний ангар");
cargo.Add(new("UR-CGA", 2005, 52000, 45.5));
cargo.Add(new("UR-CGB", 2014, 23800, 28.0));

Console.WriteLine("До перенесення:");
Console.WriteLine(hangar1);
Console.WriteLine(hangar2);
Console.WriteLine(cargo);

// Аргумент типу Airliner компілятор виводить сам.
Relocate(hangar1, hangar2, 0);
Relocate(hangar1, hangar2, 0);
Console.WriteLine("Після перенесення двох літаків:");
Console.WriteLine(hangar1);
Console.WriteLine(hangar2);
Console.WriteLine(cargo);

Airliner last = hangar2[hangar2.Count - 1]; // індексатор повертає Airliner
Console.WriteLine($"Останній літак в ангарі {hangar2.Name}: {last}");

static void Relocate<T>(Hangar<T> source, Hangar<T> target, int index)
{
    T item = source[index];
    source.RemoveAt(index);
    target.Add(item);
}

class Hangar<T>(string name)
{
    private readonly List<T> items = [];

    public string Name => name;
    public int Count => items.Count;
    public T this[int index] => items[index];

    public void Add(T item) => items.Add(item);

    public void RemoveAt(int index) => items.RemoveAt(index);

    public override string ToString() =>
        $"  {name} ({Count}): {string.Join(", ", items)}";
}

record Airliner(string TailNumber, int Year, int Hours, int Seats)
{
    public override string ToString() =>
        $"{TailNumber} ({Year}, {Hours} год, {Seats} місць)";
}

record CargoPlane(string TailNumber, int Year, int Hours, double PayloadTons)
{
    public override string ToString() =>
        $"{TailNumber} ({Year}, {Hours} год, {PayloadTons:0.#} т)";
}