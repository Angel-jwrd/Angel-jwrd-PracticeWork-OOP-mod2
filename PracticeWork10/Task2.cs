Station[] stations =
[
    new(1, "Частина №1", "Центральний", 6),
    new(2, "Частина №2", "Центральний", 4),
    new(3, "Частина №3", "Північний", 5),
    new(4, "Частина №4", "Південний", 3),
];

Callout[] callouts =
[
    new(3, "пожежа", new(6, 15), 14, 5),
    new(1, "ДТП", new(7, 40), 8, 3),
    new(2, "пожежа", new(8, 5), 11, 4),
    new(3, "пожежа", new(9, 30), 18, 12),
    new(1, "пожежа", new(11, 10), 9, 4),
    new(2, "рятування", new(12, 45), 15, 3),
    new(1, "пожежа", new(14, 20), 13, 5),
    new(3, "пожежа", new(16, 50), 12, 4),
    new(2, "пожежа", new(19, 25), 10, 4),
    new(1, "ДТП", new(21, 5), 17, 4),
];

// З'єднання з довідником і групування за районом.
var byDistrict = from c in callouts
                 join s in stations on c.StationId equals s.Id
                 group c by s.District into g
                 let total = g.Count()
                 orderby total descending
                 select new
                 {
                     District = g.Key,
                     Callouts = total,
                     Crew = g.Sum(c => c.Crew),
                     MaxArrival = g.Max(c => c.Arrival),
                 };
foreach (var d in byDistrict)
{
    Console.WriteLine($"{d.District,-12} виїздів {d.Callouts}, " +
                      $"рятувальників {d.Crew}, найбільший доїзд {d.MaxArrival} хв");
}

// Групове з'єднання кожна частина, навіть без виїздів.
var byStation = from s in stations
                join c in callouts on s.Id equals c.StationId
                    into found
                select $"{s.Name}: виїздів {found.Count()}";
foreach (string line in byStation)
{
    Console.WriteLine(line);
}

// Any, All і FirstOrDefault відповідають на окреме запитання
// і виконуються негайно.
bool bigCrew = callouts.Any(c => c.Crew > 10);
bool fastRoad = callouts
    .Where(c => c.Kind == "ДТП")
    .All(c => c.Arrival <= 12);
Callout? late = callouts
    .FirstOrDefault(c => c.Time > new TimeOnly(20, 0));
string time = late?.Time.ToString("HH:mm") ?? "немає";

Console.WriteLine($"Є виклик з понад 10 рятувальниками: {YesNo(bigCrew)}");
Console.WriteLine($"Усі ДТП з доїздом до 12 хв: {YesNo(fastRoad)}");
Console.WriteLine($"Перший виклик після 20:00: {time}");

static string YesNo(bool value) => value ? "так" : "ні";

record Station(int Id, string Name, string District, int Vehicles);
record Callout(int StationId, string Kind, TimeOnly Time, int Arrival, int Crew);