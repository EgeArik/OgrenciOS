namespace OgrenciOS
{
    // Bir dersin adı, kredisi ve iki dönemdeki notları
    // Dizilerin sırası: 0 = Y1, 1 = Y2, 2 = P1, 3 = P2. Boş not = null
    public class DersNotlari
    {
        public int DersId;
        public string Ad;
        public int Kredi;
        public int?[] Donem1 = new int?[4];
        public int?[] Donem2 = new int?[4];

        // İstenen dönemin not dizisini verir (1 veya 2)
        public int?[] DonemNotlari(int donem)
        {
            if (donem == 1)
            {
                return Donem1;
            }
            return Donem2;
        }
    }
}
