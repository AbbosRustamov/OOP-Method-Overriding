public class Duck : Animal
{
    private string Species;
    private bool CanFly;

    public Duck(string name, int age, string species, bool canFly)
           : base(name, age)
    {
        Species = species;
        CanFly = canFly;
    }

    public override void Sound()
    {
        Console.WriteLine($"{Name} (Duck, {Species}, Age: {Age}) -> Quack quack");
    }
}