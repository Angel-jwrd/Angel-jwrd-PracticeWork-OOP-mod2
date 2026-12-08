BoatStation station = new("Міський парк");

int longRentals = 0;
station.Returned += r =>
{
    if (r.Minutes > 60)
    {
        longRentals++;
    }
};

station.Return(new("Коваленко", "катамаран", 60, 4));
station.Return(new("Бондар", "каяк", 45, 1));
station.Return(new("Мельник", "весловий", 120, 3));
station.Return(new("Ткаченко", "катамаран", 95, 2));
station.Return(new("Шевченко", "каяк", 30, 2));
Console.WriteLine($"Прокатів понад годину: {longRentals}");

// Два критерії з однієї фабрики, кожен зі своїм порогом.
RentalFilter atLeastTwo = PassengersAtLeast(2);
RentalFilter atLeastFour = PassengersAtLeast(4);
Print("Від 2 пасажирів", station.Find(atLeastTwo));
Print("Від 4 пасажирів", station.Find(atLeastFour));

// Лямбда-вираз замість іменованого методу.
Print("Каяки", station.Find(r => r.BoatType == "каяк"));

// Сортування за ім'ям клієнта через лямбда-вираз.
station.Sort((a, b) => a.Client.CompareTo(b.Client));
Console.WriteLine("За ім'ям клієнта:");
Console.WriteLine(station);

// Помилка компіляції: тип делегата не вдається визначити (CS8917).
// var passed = r => r.Passengers >= 2;

// Повернутий делегат пам'ятає count і після виходу з методу.
static RentalFilter PassengersAtLeast(int count) => r => r.Passengers >= count;

static void Print(string title, List<BoatRental> rentals)
{
    Console.WriteLine($"{title}:");
    foreach (BoatRental r in rentals)
    {
        Console.WriteLine($"  {r}");
    }
}

class BoatStation(string name)
{
    private readonly List<BoatRental> rentals = [];

    public string Name => name;
    public Action<BoatRental>? Returned { get; set; }

    public void Return(BoatRental rental)
    {
        rentals.Add(rental);
        Returned?.Invoke(rental);
    }

    // Критерій обгорнуто лямбда-виразом.
    public List<BoatRental> Find(RentalFilter filter) =>
        rentals.FindAll(r => filter(r));

    public void Sort(Comparison<BoatRental> comparison) =>
        rentals.Sort(comparison);

    public override string ToString() => string.Join(
        Environment.NewLine, rentals.Select(r => $"  {r}"));
}

delegate bool RentalFilter(BoatRental rental);

record BoatRental(string Client, string BoatType, int Minutes, int Passengers)
{
    public override string ToString() =>
        $"{Client}, {BoatType}, {Minutes} хв, пасажирів: {Passengers}";
}