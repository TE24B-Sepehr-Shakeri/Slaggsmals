// // Random gen = new(67);

// int i = Random.Shared.Next(10, 20);

// Console.WriteLine(i);

// Console.ReadLine();
int heroHp = 100;
int villainHp = 100;
Random gen = new();
while (heroHp > 0 && villainHp > 0)
{
    int heroAttack = gen.Next(10, 21);
    int villainAttack = gen.Next(5, 26);
    villainHp -= heroAttack;
    heroHp -= villainAttack;
    Console.WriteLine($"Hero attacks for {heroAttack} damage. Villain HP: {Math.Max(villainHp, 0)}");
    Console.WriteLine($"Villain attacks for {villainAttack} damage. Hero HP: {Math.Max(heroHp, 0)}");
    Console.WriteLine();
}
if (heroHp > 0)
{
    Console.WriteLine("Hero wins!");
}
else
{
    Console.WriteLine("Villain wins!");
}
Console.ReadLine();


