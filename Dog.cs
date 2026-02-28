public class Dog : Animal
{
    private string Breed; 
    private bool IsTrained;

    public Dog(string name, int age, string breed, bool isTrained)
           : base(name, age)
    {
        Breed = breed;
        IsTrained = isTrained;
    }

    public override void Sound()
    {
        Console.WriteLine($"{Name} (Dog, {Breed}, Age: {Age} -> Woow woow)");
    }
}