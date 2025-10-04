using System;

namespace OkulYonetimSistemi
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== OKUL YÖNETİM SİSTEMİ ===");
            Console.WriteLine("Person Sınıfı Örnekleri\n");

            // Öğrenci nesneleri oluşturma
            Person ogrenci1 = new Person("Ahmet", "Yılmaz", new DateTime(2005, 3, 15));
            Person ogrenci2 = new Person("Ayşe", "Demir", new DateTime(2006, 7, 22));
            Person ogrenci3 = new Person("Mehmet", "Kaya", new DateTime(2004, 11, 8));

            // Öğretmen nesneleri oluşturma
            Person ogretmen1 = new Person("Fatma", "Özkan", new DateTime(1980, 5, 12));
            Person ogretmen2 = new Person("Ali", "Çelik", new DateTime(1975, 9, 30));

            Console.WriteLine("ÖĞRENCİLER:");
            Console.WriteLine("===========");
            ogrenci1.BilgileriGoster();
            ogrenci2.BilgileriGoster();
            ogrenci3.BilgileriGoster();

            Console.WriteLine("ÖĞRETMENLER:");
            Console.WriteLine("============");
            ogretmen1.BilgileriGoster();
            ogretmen2.BilgileriGoster();

            // Property'leri kullanarak bilgi güncelleme örneği
            Console.WriteLine("Bilgi Güncelleme Örneği:");
            Console.WriteLine("========================");
            Person yeniKisi = new Person();
            yeniKisi.Ad = "Zeynep";
            yeniKisi.Soyad = "Aydın";
            yeniKisi.DogumTarihi = new DateTime(2003, 12, 3);
            yeniKisi.BilgileriGoster();

            Console.WriteLine("Program tamamlandı. Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}
