public class Cat : Animal
{
    private string Color;
    private bool IsIndoor;

    public Cat(string name, int age, string color, bool isIndoor)
           : base(name, age)
    {
        Color = color;
        IsIndoor = isIndoor;
    }

    public override void Sound()
    {
        Console.WriteLine($"{Name} (Cat, {Color}, Age: {Age}) -> Myow myow");
    }
}