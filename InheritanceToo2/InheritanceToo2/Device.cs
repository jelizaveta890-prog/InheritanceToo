namespace InheritanceToo2
{
    //VIGA? Kas see klass peaks olema private?
    //See peab olema teistele classidele kättesaadav
    class Device
    {

        public required string Name;
        public void TurnOn()
        {
            Console.WriteLine(Name + " is on ");
        }
    }
}


