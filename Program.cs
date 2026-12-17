using Vererbung_Fahrzeuge;

// PKW erstellen
PKW meinAuto = new PKW("Rot", 120, 5);

// Geerbte Methoden
meinAuto.Fahren();
meinAuto.Anhalten();

// Eigene Methode von PKW
meinAuto.HupeBenutzen();

// LKW erstellen
LKW meinLaster = new LKW("Blau", 80, 18.5);

// Geerbte Methode
meinLaster.Fahren();

// Eigene Methode von LKW
meinLaster.Beladen(15);

//Motorrad erstellen
Motorrad meinMotorrad = new Motorrad("Gold", 240, 120);

// Eigene Methode von Motorrad
meinMotorrad.WheelieMachen();