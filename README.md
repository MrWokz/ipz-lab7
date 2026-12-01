# Лабораторна робота №7. Наслідування та поліморфізм у C#

**Мета:** будувати ієрархії класів, використовувати `virtual`, `override`, `base`, розуміти поліморфізм.

## Що реалізовано (`Program.cs`)
- Базовий клас `Character` та похідні `Warrior` (`strength`, `Attack()`), `Mage` (`mana`, `CastSpell()`), `Healer` (`healingPower`, `Heal()`).
- `virtual void Action()` і його `override` у кожному нащадку; виклик через базове посилання `Character c = new Warrior()`.
- `base.ShowInfo()` у нащадках для спільної частини логіки.
- Поліморфізм: масив `Character[]` з об'єктами різних типів.
- Різниця `override` та `new` на прикладі `Animal` / `Cat` / `Dog`.
- **Самостійна робота:** `Vehicle` → `CarVehicle` (`EnginePower`), `Bicycle` (`NumberOfGears`), масив `Vehicle[]`, `base.Move()`.

## Запуск
```powershell
dotnet run --project Lab07_InheritancePolymorphism
```

## Результат виконання
```text
=== Warrior і Mage ===
Character: Arthur, HP: 120
  Strength: 15
Arthur attacks with strength 15
Character: Merlin, HP: 80
  Mana: 60
Merlin casts a spell (mana left: 50)

=== Character c = new Warrior(); c.Action(); ===
Boromir: Warrior attacks!

=== Поліморфізм через Character[] ===
Arthur: Warrior attacks!
Merlin: Mage casts a spell!
Mercy: Healer supports the team!

Aria: Healing ally... (+40 HP)

=== override та new ===
Meow!
Some sound
Woof!

=== Vehicle[] ===
Tesla Model 3 is moving
  Car drives on the road, engine power 283 hp
Kross is moving
  Bicycle is pedalled, gears: 21
```
