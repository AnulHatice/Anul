
int[] dizi = new int[3];


dizi[0] = 10;
dizi[1] = 20;
dizi[2] = 30;

Array.Resize(ref dizi, 4);


dizi[3] = 40;


foreach (int i in dizi)
{
    Console.WriteLine(i);
}

Console.ReadLine();