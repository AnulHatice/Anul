using System;

class Program
{
   public delegate string MesajTemsilcisi(string metin);

    public delegate void SiralamaTemsilcisi(ref string[] dizi);

   public static string Metot1(string m) => $"[Metot 1 Çalıştı] Gelen Mesaj: {m}";
    public static string Metot2(string m) => $"[Metot 2 Çalıştı] Gelen Mesaj: {m.ToUpper()}";
    public static string Metot3(string m) => $"[Metot 3 Çalıştı] Gelen Mesaj: *** {m} ***";

    public static void SiralaAZ(ref string[] dizi)
    {
        Array.Sort(dizi);
    }

    public static void SiralaZA(ref string[] dizi)
    {
        Array.Sort(dizi);
        Array.Reverse(dizi);
    }

    public static void DiziYazdir(string[] dizi)
    {
        Console.WriteLine(string.Join(", ", dizi));
    }

    static void Main(string[] args)
    {
        Console.WriteLine("======= 9. MODÜL: TEMSİLCİLER (DELEGATES) =======");
        Console.WriteLine();

       Console.WriteLine("--- 1. Senaryo: Tekli ve Çoklu Çağrım ---");

        
        MesajTemsilcisi t1 = new MesajTemsilcisi(Metot1);
        Console.WriteLine(t1("Merhaba Hatice"));

        Console.WriteLine("\n[Çoklu Çağrım Zinciri Kuruluyor...]");
        t1 += Metot2;
        t1 += Metot3;

        Console.WriteLine(t1("Nesne Dersi Ödevi"));
        Console.WriteLine();

        Console.WriteLine("--- 2. Senaryo: Temsilci ile Daire/Sözcük Sıralama ---");

        string[] sehirler = { "Diyarbakır", "Erzurum", "Batum", "Ankara" };

        Console.Write("Sıralanmamış Dizi: ");
        DiziYazdir(sehirler);

        SiralamaTemsilcisi siralamaDel = SiralaAZ;
        siralamaDel(ref sehirler);
        Console.Write("A-Z Sıralanmış Dizi: ");
        DiziYazdir(sehirler);

        siralamaDel = SiralaZA;
        siralamaDel(ref sehirler);
        Console.Write("Z-A Sıralanmış Dizi: ");
        DiziYazdir(sehirler);

        Console.ReadLine();
    }
}