namespace SinavSonucSistemi.Models
{
    public class Kullanici
    {
        public int KullaniciID { get; set; }
        public string KullaniciAdi { get; set; }
        public string Rol { get; set; }
        public int? OgrenciID { get; set; }
        public string AdSoyad { get; set; }
    }

    public class Ogrenci
    {
        public int OgrenciID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Numara { get; set; }
        public string Sinif { get; set; }
        public string Email { get; set; }
        public string TamAd => $"{Ad} {Soyad}";
    }

    public class Ders
    {
        public int DersID { get; set; }
        public string DersAdi { get; set; }
        public string DersKodu { get; set; }
        public string Ogretmen { get; set; }
    }

    public class Not
    {
        public int NotID { get; set; }
        public int OgrenciID { get; set; }
        public int DersID { get; set; }
        public decimal Vize { get; set; }
        public decimal Final { get; set; }
        public decimal Ortalama { get; set; }
        public string HarfNotu { get; set; }
        public string Durum { get; set; }

        // Navigation
        public string OgrenciAdi { get; set; }
        public string OgrenciNumarasi { get; set; }
        public string DersAdi { get; set; }
    }
}
