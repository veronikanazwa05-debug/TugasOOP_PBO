using System;

public class Burung
{
    // Property
    public string Jenis { get; set; }
    public string Warna { get; set; }
    public bool BisaTerbang { get; set; }
    public double Kecepatan { get; set; } // km/jam

    // Konstruktor
    public Burung(string jenis, string warna, bool bisaTerbang)
    {
        Jenis = jenis;
        Warna = warna;
        BisaTerbang = bisaTerbang;
        Kecepatan = 0;
    }

    // Method tambahan (opsional, untuk demo)
    public void TampilkanInfo()
    {
        Console.WriteLine($"Burung Jenis : {Jenis}");
        Console.WriteLine($"Warna        : {Warna}");
        Console.WriteLine($"Bisa Terbang : {(BisaTerbang ? "Ya" : "Tidak")}");
    }

    public void Terbang(double kecepatan)
    {
        if (BisaTerbang)
        {
            Kecepatan = kecepatan;
            Console.WriteLine($"{Jenis} terbang dengan kecepatan {Kecepatan} km/jam.");
        }
        else
        {
            Console.WriteLine($"{Jenis} tidak bisa terbang.");
        }
    }
}