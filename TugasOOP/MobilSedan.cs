using System;

public class MobilSedan
{
    // Property
    public string Merek { get; set; }
    public string Model { get; set; }
    public string Warna { get; set; }
    public int Tahun { get; set; }
    public int JumlahPintu { get; set; }
    public double Kecepatan { get; set; } // km/jam

    // Konstruktor
    public MobilSedan(string merek, string model, string warna, int tahun, int jumlahPintu)
    {
        Merek = merek;
        Model = model;
        Warna = warna;
        Tahun = tahun;
        JumlahPintu = jumlahPintu;
        Kecepatan = 0; // saat dibuat, mobil dalam keadaan diam
    }

    // Method tambahan (opsional, untuk demo)
    public void TampilkanInfo()
    {
        Console.WriteLine($"Mobil Sedan: {Merek} {Model} ({Tahun})");
        Console.WriteLine($"Warna   : {Warna}");
        Console.WriteLine($"Pintu   : {JumlahPintu}");
        Console.WriteLine($"Kecepatan: {Kecepatan} km/jam");
    }

    public void Jalan(double tambahKecepatan)
    {
        Kecepatan += tambahKecepatan;
        Console.WriteLine($"{Merek} {Model} melaju dengan kecepatan {Kecepatan} km/jam.");
    }
}