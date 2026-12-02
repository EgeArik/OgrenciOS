using System;

namespace OgrenciOS
{
    public enum HatirlatmaTipi { OncekiAksam = 0, HerGun = 1, HerNSaat = 2, Yok = 3 }

    public enum Aciliyet { Yesil, Turuncu, Kirmizi, Gecikmis, Tamamlandi }

    public class Odev
    {
        public int Id;
        public int DersId;
        public string DersAdi;
        public string Aciklama;
        public DateTime SonTeslim;
        public int Zorluk; // 0 kolay, 1 orta, 2 zor
        public HatirlatmaTipi HatirlatmaTipi;
        public TimeSpan HatirlatmaSaati;
        public int HatirlatmaAraligiSaat;
        public DateTime? SonHatirlatma;
        public bool Tamamlandi;
        public DateTime? TamamlanmaZamani;
        public bool SeriIslendi;
        public bool Copte;
        public DateTime? CopeGidisZamani;
        public DateTime? GeriAlinmaZamani;
    }
}
