using System.ComponentModel.DataAnnotations;

namespace InheritanceToo2
{
    class Program
    {
        static void Main()
        {
            Phone p = Phone();
            p.name = "Iphone";
            p.TurnOn();
            p.Call();

            SmartWatch w = new SmartWatch();
            w.Name = "Garmin";
            w.TurnOn();
            w.ShowTime();
        }
    }
}
