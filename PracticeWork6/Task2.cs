using System.Collections;

Hotel hotel =
[
    new(305, 3, 4, 1200m),
    new(101, 1, 2, 2500m),
    new(202, 2, 3, 1800m),
    new(102, 1, 3, 1500m),
    new(201, 2, 2, 2000m),
];

Console.WriteLine("Готель (за ціною):");
foreach (Room r in hotel)
{
    Console.WriteLine($"  {r}");
}

Console.WriteLine("Не більше двох кімнат для трьох гостей:");
foreach (Room r in hotel.ForGuests(3, 2))
{
    Console.WriteLine($"  {r}");
}

class Hotel : IEnumerable<Room>
{
    private readonly List<Room> rooms = [];

    public void Add(Room room) => rooms.Add(room);

    // Кімнати в природному порядку (за ціною), хоч би як їх додавали.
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

    // Не більше count кімнат, у яких місць не менше за guests.
    public IEnumerable<Room> ForGuests(int guests, int count)
    {
        int shown = 0;
        foreach (Room r in this)
        {
            if (shown == count)
            {
                yield break;
            }
            if (r.Seats >= guests)
            {
                shown++;
                yield return r;
            }
        }
    }
}

class Room(int number, int floor, int seats, decimal price) : IComparable<Room>
{
    public int Number => number;
    public int Floor => floor;
    public int Seats => seats;
    public decimal Price => price;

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