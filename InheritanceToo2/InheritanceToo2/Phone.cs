namespace InheritanceToo2
{
    //Viga? Kas protected sobib siia?
    //ei sobi siia protected, kui ma panen protected siis näitab viga 
    class Phone : Device
    {
        internal string name;

        public void Call()
        {
            Console.WriteLine(Name + " is calling ");
        }

    }
}
