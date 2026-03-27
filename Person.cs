namespace task;

public class Person
{
    private string Name;
    private string Adrress;


    public Person(string name, string address)
    {
        Name = name;
        Adrress = address;
    }


    public string  GetName()
    {
        return Name;
    }

    public string GetAddress()
    {
        return Adrress;
    }

    public void SetAddress(string address)
    {
        Adrress = address;
    }

    public  string ToString()
    {
         return $"Person {Name},{Adrress}";
    }

}
