namespace Vererbung_Fahrzeuge
{
    public class Motorrad : Fahrzeug
    {
        public int Gewicht { get; set; }
        public Motorrad(string farbe, int geschwindigkeit, int gewicht)
           : base(farbe, geschwindigkeit)
        {
            Gewicht = gewicht;
        }

        public void WheelieMachen()
        {
            Console.WriteLine("Das Motorrad macht einen Wheelie! " + Gewicht + " KG.");
        }
    }
}