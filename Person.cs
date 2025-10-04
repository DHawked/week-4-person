using System;

namespace OkulYonetimSistemi
{
    public class Person
    {
        // Private fields
        private string ad;
        private string soyad;
        private DateTime dogumTarihi;

        // Public properties with get/set
        public string Ad
        {
            get { return ad; }
            set { ad = value; }
        }

        public string Soyad
        {
            get { return soyad; }
            set { soyad = value; }
        }

        public DateTime DogumTarihi
        {
            get { return dogumTarihi; }
            set { dogumTarihi = value; }
        }

        // Constructor
        public Person(string ad, string soyad, DateTime dogumTarihi)
        {
            this.ad = ad;
            this.soyad = soyad;
            this.dogumTarihi = dogumTarihi;
        }

        // Default constructor
        public Person()
        {
        }

        // Method to display person information
        public void BilgileriGoster()
        {
            Console.WriteLine($"Ad: {Ad}");
            Console.WriteLine($"Soyad: {Soyad}");
            Console.WriteLine($"Doğum Tarihi: {DogumTarihi:dd.MM.yyyy}");
            Console.WriteLine($"Yaş: {YasHesapla()}");
            Console.WriteLine("-------------------");
        }

        // Method to calculate age
        public int YasHesapla()
        {
            DateTime bugun = DateTime.Today;
            int yas = bugun.Year - DogumTarihi.Year;
            if (DogumTarihi.Date > bugun.AddYears(-yas))
                yas--;
            return yas;
        }
    }
}
