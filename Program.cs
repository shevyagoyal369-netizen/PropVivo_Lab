
//Character hero1 = new Character();
//hero1.name = "Arjun";

//Character hero2 = new Character();
//hero2.name = "Maya";

//Console.WriteLine($"{hero1.name} - HP: {hero1.health}");
//Console.WriteLine($"{hero2.name} - HP: {hero2.health}");



Character hero1 = new Character("Shevya");
Console.WriteLine($"{hero1.name} - HP: {hero1.health}");

// hero1.health = 999;
//cant be performed because health is set in private

hero1.takedamage(50);
Console.WriteLine($"After damage: {hero1.name} - HP: {hero1.health}");


Mage hero2 = new Mage("Raghav");
Console.WriteLine($"{hero2.name} - HP: {hero2.health}");
hero2.takedamage(50);
hero2.castfireball();
Console.WriteLine($"After damage: {hero2.name} - HP: {hero2.health}");


warrior hero3 = new warrior("Dev");
Console.WriteLine($"{hero3.name} - HP: {hero3.health}");
hero3.takedamage(50);
hero3.heavyslash();
Console.WriteLine($"After damage: {hero3.name} - HP: {hero3.health}");



List<Character> squad = new()
{
    new warrior("Thor"),
    new Mage("Merlin"),
    new Dragon("Smaug")
};

foreach(Character c in squad)
{
    c.attack();
    if(c is IFlyable flyer)
    {
        flyer.fly();
    }
    c.takedamage(25);

    Console.WriteLine($"{c.name} - HP remains : {c.health}");
}

