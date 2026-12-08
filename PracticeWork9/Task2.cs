using System.ComponentModel;

Pool pool = new("Аквапарк");
Lifeguard lifeguard = new();
VisitorCounter counter = new();

pool.Admitting += lifeguard.Check;
pool.Admitted += counter.Record;
pool.Admitted += ShowOnDisplay;

pool.Admit("Школа №5", 25);
pool.Admit("Сімейна група", 4);

// Рятувальник пішов на перерву вхід скасовано, Admitted не генерується.
lifeguard.IsOnBreak = true;
pool.Admit("Секція плавання", 12);

lifeguard.IsOnBreak = false;
pool.Admit("Туристи", 18);
Console.WriteLine($"Лічильник: {counter.Total} відвідувачів");

static void ShowOnDisplay(object? sender, GroupEventArgs e)
{
    string name = (sender as Pool)?.Name ?? "?";
    Console.WriteLine($"  Табло: {name}, {e.Group}, {e.Visitors} осіб");
}

// Дані події лише для читання той самий об'єкт
// отримують усі обробники по черзі.
class GroupEventArgs(string group, int visitors) : EventArgs
{
    public string Group => group;
    public int Visitors => visitors;
}

class Pool(string name)
{
    public string Name => name;

    // Подія перед дією обробник може скасувати вхід.
    public event EventHandler<CancelEventArgs>? Admitting;

    // Подія після дії з даними про групу.
    public event EventHandler<GroupEventArgs>? Admitted;

    public void Admit(string group, int visitors)
    {
        Console.WriteLine($"{Name}: вхід, {group}");
        CancelEventArgs check = new();
        OnAdmitting(check);
        if (check.Cancel)
        {
            Console.WriteLine("  Вхід скасовано");
            return;
        }
        OnAdmitted(new GroupEventArgs(group, visitors));
    }

    protected virtual void OnAdmitting(CancelEventArgs e) =>
        Admitting?.Invoke(this, e);

    protected virtual void OnAdmitted(GroupEventArgs e) =>
        Admitted?.Invoke(this, e);
}

class Lifeguard
{
    public bool IsOnBreak { get; set; }

    public void Check(object? sender, CancelEventArgs e)
    {
        // Обробник лише забороняє дію, false не записує.
        if (IsOnBreak)
        {
            Console.WriteLine("  Рятувальник на перерві");
            e.Cancel = true;
        }
    }
}

class VisitorCounter
{
    public int Total { get; private set; }

    public void Record(object? sender, GroupEventArgs e) =>
        Total += e.Visitors;
}