class Program
{
    static void Main()
    {
        PlaySound(
            new Dog("Alabay", 5, "German Shepherd", true),
            new Cat("Tommy", 3, "gray", true),
            new Duck("Ducky", 2, "Mallaerd", true)
        );
    }
    private static void PlaySound(params Animal[] animals)
    {
        foreach (var animal in animals)
           animal.Sound();
    }
}
