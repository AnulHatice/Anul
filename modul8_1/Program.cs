using System;

public class Insan
{
    public double Boy, Kilo;
    public string Ad;

   public Insan(string ad)
    {
        this.Ad = ad;
        this.Boy = 0.45;
        this.Kilo = 3.5;
    }

    public void Buyu()
    {
        Boy += 0.5;
        Kilo += 0.5;
    }
}

public class Ogrenci : Insan
{
    public Ogrenci(string ad) : base(ad)
    {
    }

    new public void Buyu()
    {
        this.Boy += 1.5;
        this.Kilo += 1.5;
    }
}

public class Sekil
{
    public const double PI = Math.PI;
    protected double x, y;

    public Sekil() { }

    public Sekil(double x, double y)
    {
        this.x = x;
        this.y = y;
    }

    public virtual double Alan()
    {
        return x * y;
    }
}

public class Daire : Sekil
{
    public Daire(double r) : base(r, 0) { }

    public override double Alan()
    {
        return PI * x * x;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Ogrenci birOgrenci = new Ogrenci("Ali UZUN");
        Console.WriteLine("--- Öğrenci Bilgileri ---");
        Console.WriteLine($"Adı: {birOgrenci.Ad}");
        Console.WriteLine($"Boyu: {birOgrenci.Boy}");
        Console.WriteLine($"Kilosu: {birOgrenci.Kilo}");

        Console.WriteLine("\n--- Şekil Bilgileri ---");
        Daire daire = new Daire(3.0);
        Console.WriteLine($"Dairenin Alanı: {daire.Alan()}");

        Console.ReadLine();
    }
}