namespace InheritanceToo
{
    internal  class Vehicle
    {
        public string Name;
        public int Speed;

        public virtual void Describe()
        {
            Console.WriteLine("This is a vehicle");
        }

    }
}
