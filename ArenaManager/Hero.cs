namespace ArenaManager;

public class Hero
{
    private static readonly Random Random = new();
    private readonly int maxHp;

    public string name;
    public int hp;
    public int power;
    public int wins;

    public Hero(string name, int hp, int power)
    {
        this.name = name;
        this.hp = Math.Max(1, hp);
        this.maxHp = this.hp;
        this.power = Math.Max(1, power);
        wins = 0;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"{name,-12} HP: {hp,3}/{maxHp}  Power: {power,2}  Wins: {wins}");
    }

    public void TakeDamage(int amount)
    {
        hp = Math.Max(0, hp - Math.Max(0, amount));
    }

    public void Heal()
    {
        hp = maxHp;
    }

    public bool IsAlive()
    {
        return hp > 0;
    }

    public void Attack(Hero target)
    {
        int damage = Math.Max(1, power + Random.Next(-5, 6));
        target.TakeDamage(damage);
        Console.WriteLine($"{name} hits {target.name} for {damage} damage. " +
                          $"({target.name}: {target.hp}/{target.maxHp} HP)");
    }
}

