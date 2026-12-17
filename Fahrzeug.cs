namespace Vererbung_Fahrzeuge
{
    public class Fahrzeug
    {
        public string Farbe { get; set; }
        public int Geschwindigkeit { get; set; }

        public Fahrzeug(string farbe, int geschwindigkeit)
        {
            Farbe = farbe;
            Geschwindigkeit = geschwindigkeit;
        }

        public void Fahren()
        {
            Console.WriteLine($"Das {Farbe}farbene Fahrzeug fährt mit {Geschwindigkeit} km/h.");
        }

        public void Anhalten()
        {
            Console.WriteLine("Das Fahrzeug hält an.");
            Geschwindigkeit = 0;
        }
    }
}