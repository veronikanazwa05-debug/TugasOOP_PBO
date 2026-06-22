using System;

public class Ikan
{
    // Property
    public string Jenis { get; set; }
    public string Warna { get; set; }
    public double Panjang { get; set; } // cm
    public string Habitat { get; set; } // air tawar / air laut

    // Konstruktor
    public Ikan(string jenis, string warna, double panjang, string habitat)
    {
        Jenis = jenis;
        Warna = warna;
        Panjang = panjang;
        Habitat = habitat;
    }

    // Method tambahan (opsional, untuk demo)
    public void TampilkanInfo()
    {
        Console.WriteLine($"Ikan Jenis : {Jenis}");
        Console.WriteLine($"Warna      : {Warna}");
        Console.WriteLine($"Panjang    : {Panjang} cm");
        Console.WriteLine($"Habitat    : {Habitat}");
    }

    public void Berenang()
    {
        Console.WriteLine($"Ikan {Jenis} sedang berenang di {Habitat}.");
    }
}