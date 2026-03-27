using System.Net.WebSockets;

namespace task;

    public class Animal
    {
        public string Name { get; set; }

        public Animal(string name)
        {
            Name = name;
        }

        public virtual void Greets()
        {
           
        }

      
    }