using System;

class warrior : Character
{
    public warrior(string name): base(name) { }
    public void heavyslash() =>
        Console.WriteLine($"{name} uses Heavy Slash! ");
    public override void attack()
    {
        Console.WriteLine($"{name} swings sword");
    }
}