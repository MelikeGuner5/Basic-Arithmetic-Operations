namespace DortIslemUgulaması
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Birinci sayıyı giriniz.");
            int s1=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("İkinci sayıyı giriniz.");
            int s2=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("İşlem seçiniz + - * /");
            char islem=Convert.ToChar(Console.ReadLine());

            Console.WriteLine(islem == '+' ? s1 + s2 : (islem == '-' ? s1 - s2 : (islem == '*' ? s1 * s2 : (islem == '/' && s1 < s2 ? s2/s1:s1/s2))));
        }
    }
}
