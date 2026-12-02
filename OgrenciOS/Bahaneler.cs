using System;
using System.Collections.Generic;

namespace OgrenciOS
{
    // gecikmiş ödev için hocaya söylenecek bahaneler. {ders} yerine ders adı gelir
    public static class Bahaneler
    {
        public static List<string> Liste = new List<string>
        {
            "Hocam {ders} defterimi kedim yedi, şu an veterinerde.",
            "Hocam ödevi yaptım ama bilgisayar güncelleme yaptı, 3 saattir %27'de.",
            "Hocam {ders} ödevini o kadar iyi yaptım ki kendimi tutamayıp çerçeveletmeye verdim.",
            "Hocam rüyamda teslim ettim, siz de oradaydınız aslında.",
            "Hocam ödev rüzgârda uçtu, en son komşunun balkonunda gördüm.",
            "Hocam {ders} çalışırken öyle derine daldım ki ödev kısmına gelemedim.",
            "Hocam kardeşim ödevimi resim defteri sanıp boyamış.",
            "Hocam internet gitti, ödev bulutta kaldı. Gerçek bulutta.",
            "Hocam ödevi yaptım ama yanlışlıkla {ders} yerine başka derse teslim ettim.",
            "Hocam ödev beni yaptı aslında, ben ona yenildim.",
            "Hocam {ders} ödevi için fazla araştırma yaptım, şu an 47 sekme açık.",
            "Hocam çantama koydum, çanta evde kaldı, ev de yerinde duruyor yani.",
            "Hocam ödevimi yapay zekâya yaptırmayayım dedim, kendim de yapamadım.",
            "Hocam saatler ileri alındı galiba, ben eski saate göre yetişiyordum.",
            "Hocam annem 'önce odanı topla' dedi, oda hâlâ toplanıyor.",
            "Hocam {ders} ödevini yaparken ilham bekledim, ilham gelmedi.",
            "Hocam yazıcının mürekkebi bitti, ben de bittim.",
            "Hocam teslim tarihini yanlış okumuşum, 12'yi 21 sandım.",
            "Hocam ödevi telefona kaydettim, telefon da tuvalete düştü.",
            "Hocam ödev tamam ama dosya adı 'son_son_bu_gercek_son.docx' oldu, hangisi bilemedim.",
            "Hocam {ders} kitabımı arkadaşa verdim, o da başka arkadaşa vermiş, zincir uzuyor.",
            "Hocam ödevi yaptım ama mütevazı olduğum için göstermek istemedim."
        };

        public static string Rastgele(string dersAdi, Random rastgele)
        {
            string bahane = Liste[rastgele.Next(Liste.Count)];
            return bahane.Replace("{ders}", dersAdi);
        }
    }
}
