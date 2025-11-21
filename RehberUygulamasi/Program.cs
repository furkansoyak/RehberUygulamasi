using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<string, string> rehber = new Dictionary<string, string>();
        int secim;

        do
        {
            Console.WriteLine("\n--- Telefon Rehberi ---");
            Console.WriteLine("1 - Kişi Ekle");
            Console.WriteLine("2 - Kişi Ara");
            Console.WriteLine("3 - Kişi Sil");
            Console.WriteLine("4 - Listele");
            Console.WriteLine("0 - Çıkış");
            Console.Write("Seçiminiz: ");
            secim = Convert.ToInt32(Console.ReadLine());

            switch (secim)
            {
                case 1:
                    Console.Write("İsim: ");
                    string isim = Console.ReadLine();
                    Console.Write("Telefon: ");
                    string tel = Console.ReadLine();
                    rehber[isim] = tel;
                    break;

                case 2:
                    Console.Write("Aranacak isim: ");
                    string ara = Console.ReadLine();
                    if (rehber.ContainsKey(ara))
                        Console.WriteLine($"Telefon: {rehber[ara]}");
                    else
                        Console.WriteLine("Kayıt bulunamadı!");
                    break;

                case 3:
                    Console.Write("Silinecek isim: ");
                    string sil = Console.ReadLine();
                    if (rehber.Remove(sil))
                        Console.WriteLine("Kayıt silindi.");
                    else
                        Console.WriteLine("Kayıt bulunamadı.");
                    break;

                case 4:
                    Console.WriteLine("\n--- Rehber Listesi ---");
                    foreach (var item in rehber)
                        Console.WriteLine($"{item.Key} : {item.Value}");
                    break;
            }

        } while (secim != 0);
    }
}
