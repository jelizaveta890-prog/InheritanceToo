namespace InheritanceToo // 1
{
    internal class Program
    {
        public static string Trek { get; private set; }
        public static string BMW { get; private set; }

        static void Main(string[] args)
        {
            Console.WriteLine("InheritanceToo");

            Car car1 = new Car();
            car1.Name = BMW;
            car1.Speed = 120;

            Car car2 = new Bicycle();
            car2.Name = Trek;
            car2.Speed = 20;


            car1.Describe();
            car2.Describe();

        }
    }
}
