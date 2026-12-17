using System;
using System.Collections.Generic;

namespace TypeAheadDesigner
{
    public enum Durum { Aktif, Pasif, Beklemede }

    /// <summary>Şirketteki "object -> class" dönüşümünü temsil eden örnek sınıf.</summary>
    public class Kayit
    {
        public string Ad { get; set; }
        public int Kod { get; set; }
        public decimal Fiyat { get; set; }
        public DateTime Tarih { get; set; }
        public Durum Durum { get; set; }
        public bool Stokta { get; set; }
        public int? Miktar { get; set; }

        /// <summary>Örnek veri (gerçekte veritabanı / XML / servis).</summary>
        public static List<Kayit> OrnekVeri()
        {
            string[] adlar =
            {
                "Ahtapot", "Arı", "Aslan", "Ayı", "Balina", "Baykuş", "Bukalemun", "Ceylan", "Çakal", "Çita",
                "Deve", "Domuz", "Eşek", "Fil", "Flamingo", "Geyik", "Goril", "Güvercin", "Hamsi", "Horoz",
                "Istakoz", "İguana", "İnek", "Jaguar", "Kanguru", "Karga", "Kartal", "Kaplumbağa", "Kedi", "Keçi",
                "Kelebek", "Kirpi", "Koala", "Koyun", "Kurbağa", "Kurt", "Lama", "Leopar", "Leylek", "Martı",
                "Maymun", "Midye", "Ördek", "Örümcek", "Panda", "Papağan", "Penguen", "Pelikan", "Pire", "Sincap",
                "Somon", "Su aygırı", "Şahin", "Şempanze", "Tavşan", "Tavuk", "Tilki", "Timsah", "Uğur böceği", "Vaşak",
                "Yarasa", "Yengeç", "Yılan", "Yunus", "Zebra", "Zürafa"
            };

            Random rnd = new Random(1);
            List<Kayit> liste = new List<Kayit>();
            for (int i = 0; i < adlar.Length; i++)
            {
                Kayit k = new Kayit();
                k.Ad = adlar[i];
                k.Kod = 1000 + i * 7;
                k.Fiyat = Math.Round((decimal)(rnd.NextDouble() * 5000), 2);
                k.Tarih = new DateTime(2026, 1, 1).AddDays(rnd.Next(0, 365));
                k.Durum = (Durum)(i % 3);
                k.Stokta = i % 2 == 0;
                k.Miktar = i % 5 == 0 ? (int?)null : rnd.Next(1, 500);
                liste.Add(k);
            }
            return liste;
        }
    }
}
