

namespace task;

public class Dog : Animal
{
    public Dog(string name) : base(name)
    {
        
    }

    public  override void Greets()
    {
        Console.WriteLine("woof");
    }
    
    public  virtual void Greetss()
    { 
        System.Console.WriteLine("wooof");
    } 
}
