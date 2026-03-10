
using System;

namespace Konsolentest
{
    class Program
    {
        static void Main(string[] args)
        {
            // Objekt der Klasse SegaMegaDrive erstellen
            SegaMegaDrive megaDrive = new SegaMegaDrive(
                name: "Sega Mega Drive",
                releaseYear: 1988,
                bit: 16,
                manufacturer: "Sega"
            );

            // Ausgabe der Daten
            megaDrive.PrintInfo();

            // Damit Konsole offen bleibt
            Console.WriteLine("\nDrücke eine Taste zum Beenden...");
            Console.ReadKey();
        }
    }
}