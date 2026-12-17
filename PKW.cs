namespace Vererbung_Fahrzeuge
{
    public class PKW : Fahrzeug
    {
        public int AnzahlTueren { get; set; }

        public PKW(string farbe, int geschwindigkeit, int tueren)
            : base(farbe, geschwindigkeit)
        {
            AnzahlTueren = tueren;
        }

        public void HupeBenutzen()
        {
            Console.WriteLine("Hup! Hup! (vom PKW) " + AnzahlTueren + " Tueren");
        }
    }
}