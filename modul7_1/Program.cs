// 1. Adım: Dizi ve toplam değişkeninin tanımlanması
int[] sayi = { 1, 2, 3, 4 };
int toplam = 0;

// 2. Adım: Foreach döngüsü ile elemanların toplanması
foreach (int i in sayi)
{
    toplam = toplam + i;
}

// 3. Adım: Sonucun ekrana yazdırılması
Console.WriteLine("Dizi elemanlarının toplamı: " + toplam);
Console.ReadLine();