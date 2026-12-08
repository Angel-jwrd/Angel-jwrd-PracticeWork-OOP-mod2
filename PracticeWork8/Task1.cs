BoatStation station = new("Міський парк");
station.Return(new("Коваленко", "катамаран", 60, 4));
station.Return(new("Бондар", "каяк", 45, 1));
station.Return(new("Мельник", "весловий", 120, 3));
station.Return(new("Ткаченко", "катамаран", 95, 2));
station.Return(new("Шевченко", "каяк", 30, 2));

// Методи IsCatamaran і IsCrowded передано як аргументи.
Print("Катамарани", station.Find(IsCatamaran));
Print("3 пасажири і більше", station.Find(IsCrowded));

// PriceFor повертає один із двох методів розрахунку: правило обирають за умовою.
RentalPrice weekday = BoatStation.PriceFor(weekend: false);
RentalPrice weekend = BoatStation.PriceFor(weekend: true);
Console.WriteLine($"Правила: {weekday.Method.Name}, {weekend.Method.Name}");
for (int i = 0; i < station.Count; i++)
{
    BoatRental r = station[i];
    Console.WriteLine($"  {r}: будній {weekday(r)} грн, вихідний {weekend(r)} грн");
}

static bool IsCatamaran(BoatRental rental) => rental.BoatType == "катамаран";
static bool IsCrowded(BoatRental rental) => rental.Passengers >= 3;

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
    public int Count => rentals.Count;
    public BoatRental this[int index] => rentals[index];

    public void Return(BoatRental rental) => rentals.Add(rental);

    // Зворотний виклик критерій відбору задає той, хто викликає.
    public List<BoatRental> Find(RentalFilter filter)
    {
        List<BoatRental> result = [];
        foreach (BoatRental r in rentals)
        {
            if (filter(r))
            {
                result.Add(r);
            }
        }
        return result;
    }

    // Метод повертає делегат правило оплати обирають за умовою.
    public static RentalPrice PriceFor(bool weekend) =>
        weekend ? Weekend : Weekday;

    // Будні: 5 грн за хвилину.
    private static int Weekday(BoatRental rental) => 5 * rental.Minutes;

    // Вихідні 7 грн за хвилину і ще 2 грн з кожного пасажира.
    private static int Weekend(BoatRental rental) =>
        7 * rental.Minutes + 2 * rental.Passengers;
}

delegate bool RentalFilter(BoatRental rental);
delegate int RentalPrice(BoatRental rental);

record BoatRental(string Client, string BoatType, int Minutes, int Passengers)
{
    public override string ToString() =>
        $"{Client}, {BoatType}, {Minutes} хв, пасажирів: {Passengers}";
}