namespace OgrenciOS
{
    public class Ders
    {
        public int Id;
        public string Ad;
        public int Kredi;

        // combobox'ta ders adı görünsün diye
        public override string ToString()
        {
            return Ad;
        }
    }
}
