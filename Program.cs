using System;

namespace MutlakKareAlma
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sayıları aralarında boşluk bırakarak giriniz:");

            var sayilar = (Console.ReadLine() ?? "") 
                                 .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            int toplamKucuk = 0;
            int toplamBuyuk = 0;

            foreach (var s in sayilar)
            {
                int sayi = int.Parse(s);
                int fark = Math.Abs(sayi - 67);

                if (sayi < 67)
                {
                    toplamKucuk += fark; // farkları topluyoruz
                }
                else if (sayi > 67)
                {
                    toplamBuyuk += fark * fark; // farkların karesi
                }
            }

            Console.WriteLine($"Küçükler fark toplamı: {toplamKucuk}");
            Console.WriteLine($"Büyükler kare fark toplamı: {toplamBuyuk}");
        }
    }
}
