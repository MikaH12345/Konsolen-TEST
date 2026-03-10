using System;

namespace Konsolentest
{
    public class SegaMegaDrive
    {
        // Attribute (Eigenschaften)
        public string Name { get; set; }
        public int ReleaseYear { get; set; }
        public int Bit { get; set; }
        public string Manufacturer { get; set; }

        // Konstruktor
        public SegaMegaDrive(string name, int releaseYear, int bit, string manufacturer)
        {
            Name = name;
            ReleaseYear = releaseYear;
            Bit = bit;
            Manufacturer = manufacturer;
        }

        // Methode zur Ausgabe
        public void PrintInfo()
        {
            Console.WriteLine("=== SEGA MEGA DRIVE ===");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Erscheinungsjahr: {ReleaseYear}");
            Console.WriteLine($"Bit: {Bit}-Bit");
            Console.WriteLine($"Hersteller: {Manufacturer}");
        }
    }
}
