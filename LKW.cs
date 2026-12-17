namespace Vererbung_Fahrzeuge
{
    public class LKW : Fahrzeug
    {
        public double LadegewichtInTonnen { get; set; }

        public LKW(string farbe, int geschwindigkeit, double ladegewicht)
            : base(farbe, geschwindigkeit)
        {
            LadegewichtInTonnen = ladegewicht;
        }

        public void Beladen(double tonnen)
        {
            if (tonnen <= LadegewichtInTonnen)
            {
                Console.WriteLine($"LKW wird mit {tonnen} Tonnen beladen.");
            }
            else
            {
                Console.WriteLine("Zu schwer! Nicht möglich.");
            }
        }
    }
}