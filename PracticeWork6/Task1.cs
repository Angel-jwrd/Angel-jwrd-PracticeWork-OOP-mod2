List<Room> rooms =
[
    new(305, 3, 4, 1200m),
    new(101, 1, 2, 2500m),
    new(202, 2, 3, 1800m),
    new(102, 1, 3, 1500m),
    new(201, 2, 2, 2000m),
];

// Природний порядок (IComparable<Room>) за ціною за ніч, від меншої до більшої.
rooms.Sort();
Print("За ціною (природний порядок)", rooms);

// Інший порядок задає окремий порівнювач (IComparer<Room>) поверх, потім номер.
rooms.Sort(new ByFloor());
Print("За поверхом і номером", rooms);

static void Print(string title, List<Room> list)
{
    Console.WriteLine($"{title}:");
    foreach (Room r in list)
    {
        Console.WriteLine($"  {r}");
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

class ByFloor : IComparer<Room>
{
    public int Compare(Room? x, Room? y)
    {
        if (ReferenceEquals(x, y))
        {
            return 0;
        }
        if (x is null)
        {
            return -1;
        }
        if (y is null)
        {
            return 1;
        }

        int result = x.Floor.CompareTo(y.Floor);

        // Однаковий поверх менший номер кімнати йде першим.
        return result != 0 ? result : x.Number.CompareTo(y.Number);
    }
}