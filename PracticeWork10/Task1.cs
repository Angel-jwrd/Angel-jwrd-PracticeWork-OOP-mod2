List<Callout> callouts =
[
    new(3, "пожежа", new(6, 15), 14, 5),
    new(1, "ДТП", new(7, 40), 8, 3),
    new(2, "пожежа", new(8, 5), 11, 4),
    new(3, "пожежа", new(9, 30), 18, 6),
    new(1, "пожежа", new(11, 10), 9, 4),
    new(2, "рятування", new(12, 45), 15, 3),
    new(1, "пожежа", new(14, 20), 13, 5),
    new(3, "пожежа", new(16, 50), 12, 4),
    new(2, "пожежа", new(19, 25), 10, 4),
    new(1, "ДТП", new(21, 5), 17, 4),
];

const int normMinutes = 10;

// Вираз запиту пожежі, де доїзд перевищив норматив.
// Перевищення в хвилинах обчислюємо в частині let.
var overdue = from c in callouts
              let overrun = c.Arrival - normMinutes
              where c.Kind == "пожежа" && overrun > 0
              orderby c.StationId, overrun descending
              select new { c.StationId, c.Time, Overrun = overrun };

// Той самий запит викликами методів.
var overdueMethods = callouts
    .Select(c => new { Callout = c, Overrun = c.Arrival - normMinutes })
    .Where(x => x.Callout.Kind == "пожежа" && x.Overrun > 0)
    .OrderBy(x => x.Callout.StationId)
    .ThenByDescending(x => x.Overrun)
    .Select(x => new { x.Callout.StationId, x.Callout.Time, x.Overrun });

Print("Пожежі з перевищенням нормативу 10 хв", overdue);
bool same = overdue.SequenceEqual(overdueMethods);
Console.WriteLine($"Результати однакові: {(same ? "так" : "ні")}");

// ToList() виконує запит зараз і зберігає знімок результату;
// overdue виконується заново під час кожного перебору.
var snapshot = overdue.ToList();
callouts.Add(new(2, "пожежа", new(22, 30), 16, 5));
Console.WriteLine($"Знімок: {snapshot.Count}, запит: {overdue.Count()}");

static void Print<T>(string title, IEnumerable<T> items)
{
    Console.WriteLine($"{title}:");
    foreach (T item in items)
    {
        Console.WriteLine($"  {item}");
    }
}

record Callout(int StationId, string Kind, TimeOnly Time, int Arrival, int Crew);