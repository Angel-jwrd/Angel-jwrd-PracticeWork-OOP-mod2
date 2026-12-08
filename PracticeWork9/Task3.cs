Pool pool = new KidsPool("Дитячий", 8);

using (ReceptionScreen screen = new(pool))
{
    Console.WriteLine($"Підписників Admitted: {pool.Subscribers}");
    pool.Admit("Група 1", 12);
    pool.Admit("Група 2", 20);
}

// Після Dispose() екран рецепції вже не в списку виклику.
Console.WriteLine($"Підписників Admitted: {pool.Subscribers}");
pool.Admit("Група 3", 5);

class GroupEventArgs(string group, int visitors) : EventArgs
{
    public string Group => group;
    public int Visitors => visitors;
}

class Pool(string name)
{
    public string Name => name;
    public event EventHandler<GroupEventArgs>? Admitted;

    public int Subscribers =>
        Admitted?.GetInvocationList().Length ?? 0;

    public void Admit(string group, int visitors)
    {
        Console.WriteLine($"{Name}: вхід, {group}");
        OnAdmitted(new GroupEventArgs(group, visitors));
    }

    protected virtual void OnAdmitted(GroupEventArgs e) =>
        Admitted?.Invoke(this, e);
}

// Дитячий басейн рахує, скільки аніматорів потрібно групі.
class KidsPool(string name, int childrenPerAnimator) : Pool(name)
{
    protected override void OnAdmitted(GroupEventArgs e)
    {
        // Округлення вгору (n + k - 1) / k.
        int animators =
            (e.Visitors + childrenPerAnimator - 1) / childrenPerAnimator;
        Console.WriteLine($"  Аніматорів: {animators}");
        base.OnAdmitted(e);
    }
}

class ReceptionScreen : IDisposable
{
    private readonly Pool pool;

    public ReceptionScreen(Pool pool)
    {
        this.pool = pool;
        pool.Admitted += Show;
    }

    private void Show(object? sender, GroupEventArgs e) =>
        Console.WriteLine($"  Рецепція: {e.Group}, {e.Visitors} осіб");

    // Хто підписався, той і відписується.
    public void Dispose() => pool.Admitted -= Show;
}