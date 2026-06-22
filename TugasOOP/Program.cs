using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== Class MobilSedan =====");
        MobilSedan sedan = new MobilSedan("Toyota", "Camry", "Hitam", 2024, 4);
        sedan.TampilkanInfo();
        sedan.Jalan(80);

        Console.WriteLine("\n===== Class Ikan =====");
        Ikan ikan = new Ikan("Lele", "Abu-abu", 25.5, "Air Tawar");
        ikan.TampilkanInfo();
        ikan.Berenang();

        Console.WriteLine("\n===== Class Burung =====");
        Burung burung = new Burung("Elang", "Coklat", true);
        burung.TampilkanInfo();
        burung.Terbang(60);

        Console.WriteLine("\n===== Class Komputer =====");
        Komputer komputer = new Komputer("Asus", "Intel Core i7", 16, 512);
        komputer.TampilkanInfo();
        komputer.Nyalakan();
    }
}