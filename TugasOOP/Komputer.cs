using System;

public class Komputer
{
    // Property
    public string Merek { get; set; }
    public string Processor { get; set; }
    public int RAM { get; set; } // dalam GB
    public int Penyimpanan { get; set; } // dalam GB
    public bool Status { get; set; } // true = menyala, false = mati

    // Konstruktor
    public Komputer(string merek, string processor, int ram, int penyimpanan)
    {
        Merek = merek;
        Processor = processor;
        RAM = ram;
        Penyimpanan = penyimpanan;
        Status = false; // saat dibuat, komputer dalam keadaan mati
    }

    // Method tambahan (opsional, untuk demo)
    public void TampilkanInfo()
    {
        Console.WriteLine($"Komputer  : {Merek}");
        Console.WriteLine($"Processor : {Processor}");
        Console.WriteLine($"RAM       : {RAM} GB");
        Console.WriteLine($"Penyimpanan: {Penyimpanan} GB");
        Console.WriteLine($"Status    : {(Status ? "Menyala" : "Mati")}");
    }

    public void Nyalakan()
    {
        Status = true;
        Console.WriteLine($"Komputer {Merek} sekarang menyala.");
    }

    public void Matikan()
    {
        Status = false;
        Console.WriteLine($"Komputer {Merek} sekarang dimatikan.");
    }
}