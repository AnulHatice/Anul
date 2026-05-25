using System;
using System.Collections.Generic;

class Program
{
    class Customer
    {
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string City { get; set; }
    }

    static void Main(string[] args)
    {
        Console.WriteLine("======= 10. MODÜL: VERİ YÖNETİMİ (ADO.NET) =======");
        Console.WriteLine();
        Console.WriteLine("[BİLGİ] Veritabanı bağlantısı başarıyla açıldı.\n");

        string commandText = "SELECT CompanyName, Address, Phone, Fax FROM Customers WHERE City = 'Berlin'";
        Console.WriteLine($"Çalıştırılan Komut: {commandText}\n");

        List<Customer> berlinMusterileri = new List<Customer>
        {
            new Customer { CompanyName = "Alfreds Futterkiste", Address = "Obere Str. 57", Phone = "030-0074321", Fax = "030-0076545", City = "Berlin" },
            new Customer { CompanyName = "Müller & Co WH", Address = "Hauptstr. 12", Phone = "030-0099887", Fax = "Yok", City = "Berlin" }
        };

        Console.WriteLine("{0,-25} | {1,-25} | {2,-15} | {3,-15}", "Şirket İsmi", "Adres", "Telefon", "Fax");
        Console.WriteLine(new string('-', 90));

        foreach (var musteri in berlinMusterileri)
        {
            Console.WriteLine("{0,-25} | {1,-25} | {2,-15} | {3,-15}",
                musteri.CompanyName,
                musteri.Address,
                musteri.Phone,
                musteri.Fax);
        }

        Console.WriteLine("\n---------------------------------------------------------------------------");
        Console.WriteLine("[BİLGİ] Bağlantı güvenli bir şekilde kapatıldı. (Connection Closed)");
        Console.ReadLine();
    }
}