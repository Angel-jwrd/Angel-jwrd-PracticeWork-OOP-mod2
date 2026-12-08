BoatStation station = new("Міський парк");
DayReport report = new();

// Три обробники в списку виклику одного делегата.
station.Returned += PrintReceipt;
station.Returned += report.Record;
station.Returned += WarnDuty;
Console.WriteLine($"Обробників: {Count(station.Returned)}");
station.Return(new("Коваленко", "катамаран", 60, 3));
station.Return(new("Бондар", "каяк", 120, 1));

// Квитанції вимкнули обробник вилучено зі списку.
station.Returned -= PrintReceipt;
Console.WriteLine($"Обробників: {Count(station.Returned)}");
station.Return(new("Мельник", "весловий", 45, 2));
station.Return(new("Ткаченко", "катамаран", 95, 4));
Console.WriteLine($"Загальний час прокату: {report.TotalMinutes} хв");

station.Sort(ByDurationDescending);
Console.WriteLine("За тривалістю (від довшої):");
Console.WriteLine(station);

static int Count(Action<BoatRental>? handlers) =>
    handlers?.GetInvocationList().Length ?? 0;

// Статичний обробник: друкує квитанцію.
static void PrintReceipt(BoatRental r) =>
    Console.WriteLine($"  Квитанція: {r.Client}, {r.BoatType}, {r.Minutes} хв");

// Статичний обробник повідомляє чергового про прокат понад 90 хв.
static void WarnDuty(BoatRental r)
{
    if (r.Minutes > 90)
    {
        Console.WriteLine($"  Черговому: {r.Client} — прокат {r.Minutes} хв (понад 90)");
    }
}

static int ByDurationDescending(BoatRental a, BoatRental b) =>
    b.Minutes.CompareTo(a.Minutes);

class BoatStation(string name)
{
    private readonly List<BoatRental> rentals = [];

    public string Name => name;

    // Стандартний делегат, що робити після повернення човна.
    public Action<BoatRental>? Returned { get; set; }

    public void Return(BoatRental rental)
    {
        rentals.Add(rental);
        Returned?.Invoke(rental); // викликає всі обробники по черзі
    }

    public void Sort(Comparison<BoatRental> comparison) =>
        rentals.Sort(comparison);

    public override string ToString() => string.Join(
        Environment.NewLine, rentals.Select(r => $"  {r}"));
}

// Обробник-метод екземпляра рахує загальний час прокату за день.
class DayReport
{
    public int TotalMinutes { get; private set; }

    public void Record(BoatRental rental) => TotalMinutes += rental.Minutes;
}

record BoatRental(string Client, string BoatType, int Minutes, int Passengers)
{
    public override string ToString() =>
        $"{Client}, {BoatType}, {Minutes} хв, пасажирів: {Passengers}";
}