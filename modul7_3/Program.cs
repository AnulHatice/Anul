using System.Collections;


ArrayList liste = new ArrayList();

liste.Add("Hatice"); 
liste.Add(12);       
liste.Add(true);     


foreach (var eleman in liste)
{
    Console.WriteLine(eleman);
}

Console.ReadLine();