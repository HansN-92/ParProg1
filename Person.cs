using System;

public class Person
{
	public string Name;
	public int Age;
	public string Hobby;
	public Person(string name, int age, string hobby)
	{
		Name = name;
		Age = age;
		Hobby = hobby;
	}
	public void Introduce()
	{
		Console.WriteLine($"Hi, my name is {Name}, I am {Age} years old and I like {Hobby}.");
    }
}
