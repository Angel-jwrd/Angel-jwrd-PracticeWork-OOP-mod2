using System.Collections;

Hotel hotel =
[
    new(305, 3, 4, 1200m),
    new(101, 1, 2, 2500m),
    new(202, 2, 3, 1800m),
    new(102, 1, 3, 1500m),
    new(201, 2, 2, 2000m),
];

// Прайс-лист на свята готують на копії готелю.
var holidayHotel = (Hotel)hotel.Clone();
foreach (Room r in holidayHotel)
{
    r.Price *= 1.25m;
}

Print("Оригінал", hotel);
Print("Копія зі святковими цінами (+25%)", holidayHotel);

static void Print(string title, Hotel h)
{
    Console.WriteLine($"{title}:");
    foreach (Room r in h)
    {
        Console.WriteLine($"  {r}");
    }
}

class Hotel : IEnumerable<Room>, ICloneable
{
    private readonly List<Room> rooms = [];

    public void Add(Room room) => rooms.Add(room);

    public IEnumerator<Room> GetEnumerator()
    {
        List<Room> sorted = [.. rooms];
        sorted.Sort();
        foreach (Room r in sorted)
        {
            yield return r;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // Глибока копія новий список і нові об'єкти Room.
    public object Clone()
    {
        var copy = new Hotel();
        foreach (Room r in rooms)
        {
            copy.Add(r.Copy());
        }
        return copy;
    }
}

class Room(int number, int floor, int seats, decimal price) : IComparable<Room>
{
    public int Number => number;
    public int Floor => floor;
    public int Seats => seats;
    public decimal Price { get; set; } = price;

    public Room Copy() => new(Number, Floor, Seats, Price);

    public int CompareTo(Room? other)
    {
        if (other is null)
        {
            return 1;
        }
        return Price.CompareTo(other.Price);
    }

    public override string ToString() =>
        $"№{Number,-4} пов. {Floor} місць: {Seats} {Price,5:F0} грн";
}