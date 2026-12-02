namespace OgrenciOS
{
    // dizi sırası: Y1, Y2, P1, P2
    public class DersNotlari
    {
        public int DersId;
        public string Ad;
        public int Kredi;
        public int?[] Donem1 = new int?[4];
        public int?[] Donem2 = new int?[4];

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
