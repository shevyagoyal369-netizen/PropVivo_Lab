using System;

class Dragon : Character, IFlyable
{
    public Dragon(string name) : base(name) { }
    public override void attack()
    {
        Console.WriteLine($"{name} breathes fire");
    }
    public void fly()
    {
        Console.WriteLine($"{name} takes flight");
    }
}

