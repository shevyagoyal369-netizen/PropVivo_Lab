using System;

class Mage : Character
{
    public Mage(string name) : base(name) { }
    public void castfireball() =>
        Console.WriteLine($"{name} casts fireball! ");
    public override void attack()
    {
        Console.WriteLine($"{name} swings sword");
    }
}
