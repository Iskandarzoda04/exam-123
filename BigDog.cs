
namespace task
{

    public class BigDog : Animal
    {
        public BigDog(string name) : base(name)
        {
            
        } 
        

    
        public override void Greets()
        {
            Console.WriteLine("Woooow");
        }

               public virtual void Greets(Dog dog)
        {
            Console.WriteLine("Woooow");
        }

       
        public virtual void Greetss()
        {
            Console.WriteLine("Woow");
        }
    }
}