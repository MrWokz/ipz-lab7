// Лабораторна робота №7. Наслідування та поліморфізм у C#.
Console.OutputEncoding = System.Text.Encoding.UTF8;

// ---------- 1–2. Базовий і похідні класи ----------
Console.WriteLine("=== Warrior і Mage ===");
var warrior = new Warrior("Arthur", 120, 15);
var mage = new Mage("Merlin", 80, 60);
warrior.ShowInfo();
warrior.Attack();
mage.ShowInfo();
mage.CastSpell();

// ---------- 3. virtual / override: базове посилання ----------
Console.WriteLine();
Console.WriteLine("=== Character c = new Warrior(); c.Action(); ===");
Character c = new Warrior("Boromir", 110, 12);
c.Action();

// ---------- 5. Поліморфізм: масив Character[] ----------
Console.WriteLine();
Console.WriteLine("=== Поліморфізм через Character[] ===");
Character[] party =
{
    new Warrior("Arthur", 120, 15),
    new Mage("Merlin", 80, 60),
    new Healer("Mercy", 70, 35),
};
foreach (Character member in party)
    member.Action();

// Healer: власний метод
Console.WriteLine();
var healer = new Healer("Aria", 65, 40);
healer.Heal();

// ---------- Різниця між override та new ----------
Console.WriteLine();
Console.WriteLine("=== override та new ===");
Animal a1 = new Cat();
Animal a2 = new Dog();
a1.MakeSound(); // override  -> Meow!
a2.MakeSound(); // new (приховування) -> викликається метод базового класу
((Dog)a2).MakeSound();

// ---------- Самостійна: Vehicle ----------
Console.WriteLine();
Console.WriteLine("=== Vehicle[] ===");
Vehicle[] vehicles =
{
    new CarVehicle("Tesla Model 3", 283),
    new Bicycle("Kross", 21),
};
foreach (Vehicle v in vehicles)
    v.Move();

// ==================== Класи ====================

class Character
{
    public string name;
    public int health;

    public Character(string name, int health)
    {
        this.name = name;
        this.health = health;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Character: {name}, HP: {health}");
    }

    public virtual void Action()
    {
        Console.WriteLine($"{name} does something");
    }
}

class Warrior : Character
{
    public int strength;

    public Warrior(string name, int health, int strength) : base(name, health)
    {
        this.strength = strength;
    }

    public void Attack()
    {
        Console.WriteLine($"{name} attacks with strength {strength}");
    }

    public new void ShowInfo()
    {
        base.ShowInfo(); // спільна частина з базового класу
        Console.WriteLine($"  Strength: {strength}");
    }

    public override void Action()
    {
        Console.WriteLine($"{name}: Warrior attacks!");
    }
}

class Mage : Character
{
    public int mana;

    public Mage(string name, int health, int mana) : base(name, health)
    {
        this.mana = mana;
    }

    public void CastSpell()
    {
        Console.WriteLine($"{name} casts a spell (mana left: {mana - 10})");
    }

    public new void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"  Mana: {mana}");
    }

    public override void Action()
    {
        Console.WriteLine($"{name}: Mage casts a spell!");
    }
}

class Healer : Character
{
    public int healingPower;

    public Healer(string name, int health, int healingPower) : base(name, health)
    {
        this.healingPower = healingPower;
    }

    public void Heal()
    {
        Console.WriteLine($"{name}: Healing ally... (+{healingPower} HP)");
    }

    public override void Action()
    {
        Console.WriteLine($"{name}: Healer supports the team!");
    }
}

class Animal
{
    public virtual void MakeSound()
    {
        Console.WriteLine("Some sound");
    }
}

class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Meow!");
    }
}

class Dog : Animal
{
    public new void MakeSound()
    {
        Console.WriteLine("Woof!");
    }
}

class Vehicle
{
    public string Name;

    public Vehicle(string name) { Name = name; }

    public virtual void Move()
    {
        Console.WriteLine($"{Name} is moving");
    }
}

class CarVehicle : Vehicle
{
    public int EnginePower { get; set; }

    public CarVehicle(string name, int enginePower) : base(name)
    {
        EnginePower = enginePower;
    }

    public override void Move()
    {
        base.Move();
        Console.WriteLine($"  Car drives on the road, engine power {EnginePower} hp");
    }
}

class Bicycle : Vehicle
{
    public int NumberOfGears { get; set; }

    public Bicycle(string name, int numberOfGears) : base(name)
    {
        NumberOfGears = numberOfGears;
    }

    public override void Move()
    {
        base.Move();
        Console.WriteLine($"  Bicycle is pedalled, gears: {NumberOfGears}");
    }
}
