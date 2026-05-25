using System;

namespace modul11_1
{
    class Ucgen
    {
        private int kenar1Uzunluk = 10;
        private int kenar2Uzunluk = 10;
        private int kenar3Uzunluk = 10;

        public int Kenar1Uzunluk
        {
            get { return kenar1Uzunluk; }
            set { this.kenar1Uzunluk = value; }
        }

        public int Kenar2Uzunluk
        {
            get { return kenar2Uzunluk; }
            set { this.kenar2Uzunluk = value; }
        }

        public int Kenar3Uzunluk
        {
            get { return kenar3Uzunluk; }
            set { this.kenar3Uzunluk = value; }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("======= NESNE TABANLI PROGRAMLAMA: 11. MODÜL TÜM FAALİYETLER =======");
            Console.WriteLine();

            Console.WriteLine(">>> Öğrenme Faaliyeti 1 Çıktıları:");
            EkranPozisyonu orijin = new EkranPozisyonu(0, 0);
            int xPos = orijin.X;
            Console.WriteLine("[BİLGİ] Orijin X değeri: " + xPos);

            int xpos = orijin.OkuX();
            orijin.YazX(xpos + 10);
            orijin.X += 10;

            EkranPozisyonu2 orijin2 = new EkranPozisyonu2(0, 0);
            orijin2.X = 200;
            orijin2.X += 10;
            Console.WriteLine($"orijin2 Nesnesinin Yeni X Pozisyonu: {orijin2.X}");
            Console.WriteLine();

            Console.WriteLine(">>> Öğrenme Faaliyeti 2 Çıktıları:");
            IEkranPozisyonu pos = new EkranPozisyonuArayuz();
            pos.X = 100;
            pos.Y = 200;
            Console.WriteLine($"[BİLGİ] Arayüz Konumu -> X: {pos.X}, Y: {pos.Y}");
            Console.WriteLine();

            Ucgen ucgen1 = new Ucgen { Kenar1Uzunluk = 20 };
            Ucgen ucgen2 = new Ucgen { Kenar1Uzunluk = 20, Kenar2Uzunluk = 15 };
            Ucgen ucgen3 = new Ucgen { Kenar1Uzunluk = 20, Kenar2Uzunluk = 15, Kenar3Uzunluk = 10 };

            Console.WriteLine("Üçgen 1 Kenarları: " + ucgen1.Kenar1Uzunluk + ", " + ucgen1.Kenar2Uzunluk + ", " + ucgen1.Kenar3Uzunluk);
            Console.WriteLine("Üçgen 2 Kenarları: " + ucgen2.Kenar1Uzunluk + ", " + ucgen2.Kenar2Uzunluk + ", " + ucgen2.Kenar3Uzunluk);
            Console.WriteLine("Üçgen 3 Kenarları: " + ucgen3.Kenar1Uzunluk + ", " + ucgen2.Kenar2Uzunluk + ", " + ucgen3.Kenar3Uzunluk);

            Console.WriteLine("\nModül 11 faaliyetleri hatasız ve birleşik olarak bitti.");
            Console.ReadKey();
        }
    }
}