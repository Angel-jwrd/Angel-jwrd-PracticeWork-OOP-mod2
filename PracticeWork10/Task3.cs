using System.Collections;

// Виклики додано за частинами, а не за часом;
// журнал перебирає їх у хронологічному порядку.
CalloutLog log =
[
    new(1, "ДТП", new(6, 25), 8, 3),
    new(1, "пожежа", new(11, 10), 9, 4),
    new(1, "пожежа", new(14, 20), 13, 5),
    new(1, "пожежа", new(15, 30), 11, 5),
    new(1, "ДТП", new(21, 5), 17, 4),
    new(2, "пожежа", new(6, 50), 11, 4),
    new(2, "рятування", new(11, 30), 15, 3),
    new(2, "пожежа", new(15, 5), 10, 4),
    new(2, "ДТП", new(21, 20), 7, 3),
    new(3, "пожежа", new(6, 10), 14, 5),
    new(3, "пожежа", new(8, 25), 18, 12),
    new(3, "пожежа", new(14, 40), 12, 4),
    new(3, "рятування", new(21, 45), 16, 6),
];

// Власний оператор у ланцюжку зі стандартним Where.
var bigWaves = log.Waves(30)
    .Where(w => w.Length >= 3)
    .Select(w => (Start: w[0].Time, Count: w.Length));

Console.WriteLine("Хвилі з трьох і більше викликів:");
foreach (var w in bigWaves)
{
    Console.WriteLine($"  з {w.Start:HH:mm}, викликів: {w.Count}");
}

// Негайний оператор TrimmedMean після Select.
double mean = log.Select(c => (double)c.Arrival).TrimmedMean();
Console.WriteLine($"Усічене середнє часу доїзду: {mean:0.0} хв");

static class CalloutExtensions
{
    extension(IEnumerable<Callout> callouts)
    {
        // Потоковий оператор виклик належить до тієї самої хвилі,
        // якщо надійшов не пізніше minutes хвилин після попереднього.
        // Виклики мають надходити за часом.
        public IEnumerable<Callout[]> Waves(int minutes)
        {
            List<Callout> wave = [];
            foreach (Callout c in callouts)
            {
                if (wave.Count > 0
                    && (c.Time - wave[^1].Time).TotalMinutes > minutes)
                {
                    yield return wave.ToArray();
                    wave = [];
                }
                wave.Add(c);
            }
            if (wave.Count > 0)
            {
                yield return wave.ToArray();
            }
        }
    }

    extension(IEnumerable<double> values)
    {
        // Негайне виконання перебирає послідовність одразу.
        // Середнє без одного найбільшого й одного найменшого значення.
        public double TrimmedMean()
        {
            double[] sorted = [.. values.Order()];
            if (sorted.Length == 0)
            {
                throw new InvalidOperationException("Немає даних");
            }
            if (sorted.Length < 3)
            {
                return sorted.Average(); // замало значень: звичайне середнє
            }
            return sorted[1..^1].Average();
        }
    }
}

// Журнал виїздів перебір у хронологічному порядку.
class CalloutLog : IEnumerable<Callout>
{
    private readonly List<Callout> items = [];

    public void Add(Callout callout) => items.Add(callout);

    public IEnumerator<Callout> GetEnumerator()
    {
        foreach (Callout c in items.OrderBy(c => c.Time))
        {
            yield return c;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

record Callout(int StationId, string Kind, TimeOnly Time, int Arrival, int Crew);