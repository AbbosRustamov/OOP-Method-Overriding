using System;

public class Animal
{
    protected string Name;
    protected int Age;

    public Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public virtual void Sound()
    {
        Console.WriteLine("Some animal sound...");
    }
}