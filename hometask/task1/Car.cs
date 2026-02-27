
public class Car : IVehicle
{
    public int Fuel{get;set;}
    public Car(int fuel)
    {
        Fuel = fuel;
    }
    public void Drive()
    {
        if (Fuel > 0)
        {
            Console.WriteLine("Driving");
        }
        else
        {
            Console.WriteLine("No fuel");
        }
    }
    public bool Refuel(int cnt)
    {
        Fuel += cnt;
        return true;
    }
}