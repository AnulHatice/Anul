using System;
using System.Collections;
class Urun
{
    public string UrunAdi { get; set; }
    public double Fiyat { get; set; }
}

class Sepet
{
    public delegate void UrunEklendiHandler(double toplamTutar);
    public event UrunEklendiHandler OnUrunEklendi;

    private ArrayList urunListesi = new ArrayList();
    public double ToplamTutar { get; private set; } = 0;

    public void UrunEkle(Urun yeniUrun)
    {
        urunListesi.Add(yeniUrun);
        ToplamTutar += yeniUrun.Fiyat;

       if (OnUrunEklendi != null)
        {
            OnUrunEklendi(ToplamTutar);
        }
    }
}
class Makine
{
    public delegate void YuksekSicaklikHandler();
    public event YuksekSicaklikHandler OnTehlikeliSicaklik;

    private int _sicaklik;
    public int Sicaklik
    {
        get { return _sicaklik; }
        set
        {
            _sicaklik = value;
            Console.WriteLine($"Makine Mevcut Sıcaklığı: {_sicaklik}°C");

            if (_sicaklik > 1000 && OnTehlikeliSicaklik != null)
            {
                OnTehlikeliSicaklik();
            }
        }
    }

    public void MakineyiKapat()
    {
        Console.WriteLine("[ACİL DURUM] Sıcaklık kritik seviyeyi aştı! Makine güvenli bir şekilde KAPATILDI.");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("======= 9. MODÜL: OLAYLAR (EVENTS) =======");
        Console.WriteLine();

        Console.WriteLine("--- 1. Uygulama: Alışveriş Sepeti ---");
        Sepet sepetim = new Sepet();

        sepetim.OnUrunEklendi += Sepet_OnUrunEklendi;

        for (int i = 1; i <= 2; i++)
        {
            Urun u = new Urun();
            Console.Write($"{i}. Ürün Adını Giriniz: ");
            u.UrunAdi = Console.ReadLine();
            Console.Write($"{i}. Ürün Fiyatını Giriniz: ");
            u.Fiyat = Convert.ToDouble(Console.ReadLine());

            sepetim.UrunEkle(u); 
            Console.WriteLine();
        }

       Console.WriteLine("--- 2. Uygulama: Makine Sıcaklık Kontrolü ---");
        Makine endustriyelMakine = new Makine();

        endustriyelMakine.OnTehlikeliSicaklik += endustriyelMakine.MakineyiKapat;

        Random rnd = new Random();
        while (true)
        {
            int anlikSicaklik = rnd.Next(800, 1201);
            endustriyelMakine.Sicaklik = anlikSicaklik;

            if (anlikSicaklik > 1000)
            {
                break; 
            }
            System.Threading.Thread.Sleep(1000); 
        }

        Console.ReadLine();
    }

    private static void Sepet_OnUrunEklendi(double toplamTutar)
    {
        Console.WriteLine($"[OLAY TETİKLENDİ] Sepete yeni bir ürün eklendi! Güncel Toplam Tutar: {toplamTutar} TL");
    }
}