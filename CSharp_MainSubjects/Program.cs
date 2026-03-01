using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_MainSubjects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Kontroller
            bool yazdirmaCalisma = false;
            bool stringCalisma = false;          
            bool intCalisma = false;


            #region Yazdırma Komutları
            
            if (yazdirmaCalisma)
            {
                //Örnek
                //Console.WriteLine("Merhaba Dünya");
                //Console.Write("Selam");

                //Buradan aşağısı gerçek kod

                Console.WriteLine("***** Yemek Kategorileri *****");
                Console.WriteLine();
                Console.WriteLine("1-Çorbalar");
                Console.WriteLine("2-Ana Yemekler");
                Console.WriteLine("3-Soğuk Başlangıçlar");
                Console.WriteLine("4-Salatalar");
                Console.WriteLine("5-Tatlılar");
                Console.WriteLine("6-İçecekler");
                Console.WriteLine();
                Console.WriteLine("***** Yemek Kategorileri *****");

            }

            #endregion

            #region String Değişkenler

            if (stringCalisma)
            {
                //Açıklama
                //Önce Değişken_türü sonra da değişken adı yazılır;
                //Örnek
                    //string name;
                    //name = "Rıdvan";
                    //Console.Write(name);

                //Buradan aşağısı gerçek kod

                string customerName;
                string customerSurname;
                string customerPhone;
                string customerEmail, district, city;

                customerName = "Rıdvan";
                customerSurname = "TOPCU";
                customerPhone = "+90 530 781 2873";
                customerEmail = "topcuridvn1@gmail.com";
                district = "Pendik";
                city = "İstanbul";

                Console.WriteLine("**** Rezervasyon Kartı ****");
                Console.WriteLine();
                Console.WriteLine("----------------------");
                Console.WriteLine("Müşteri= " + customerName + " " + customerSurname);
                Console.WriteLine("İletişim: " + customerPhone);
                Console.WriteLine("Email Adresi: " + customerEmail);
                Console.WriteLine("Adres: " + district + "/" + city);
                Console.WriteLine("----------------------");

                Console.WriteLine();

                customerName = "Anzhela";
                customerSurname = "Zakharova";
                customerPhone = "+90 546 102 1604";
                customerEmail = "anzhela.zakharova.98@inbox.ru";
                district = "Pendik";
                city = "İstanbul";

                Console.WriteLine("----------------------");
                Console.WriteLine("Müşteri= " + customerName + " " + customerSurname);
                Console.WriteLine("İletişim: " + customerPhone);
                Console.WriteLine("Email Adresi: " + customerEmail);
                Console.WriteLine("Adres: " + district + "/" + city);
                Console.WriteLine("----------------------");
            }

            #endregion

            #region Integer Değişkenler

            if (intCalisma)
            {
                //Açıklama
                //int tam sayı değişkenler
                //Örnek
                //int number = 24;
                //Console.WriteLine(number);

                int hamburgerPrice = 300;
                int cokePrice = 35;
                int waterPrice = 10;
                int friesPrice = 50;
                int pizzaPrice = 259;
                int lemonadePrice = 30;

                Console.WriteLine("***** Restoran Menü Fiyatı *****");
                Console.WriteLine();
                Console.WriteLine("-----Hamburger: " + hamburgerPrice + " TL");
                Console.WriteLine("-----Kola: " + cokePrice + " TL");
                Console.WriteLine("-----Su: " + waterPrice + " TL");
                Console.WriteLine("-----Kızartmalar: " + friesPrice + " TL");
                Console.WriteLine("-----Pizza: " + pizzaPrice + " TL");
                Console.WriteLine("-----Limonata: " + lemonadePrice + " TL");
                Console.WriteLine();
                Console.WriteLine("***** Restoran Menü Fiyatı *****");
                Console.WriteLine();
                Console.WriteLine();

                int hamburgerCount;
                int cokeCount;
                int waterCount;
                int friesCount;
                int pizzaCount;
                int lemonadeCount;
                                
                hamburgerCount = 3;
                cokeCount = 3;
                waterCount = 3;
                friesCount = 1;
                pizzaCount = 0;
                lemonadeCount = 0;

                int totalHamburgerPrice;
                int totalCokePrice;
                int totalWaterPrice;
                int totalFriesPrice;
                int totalPizzaPrice;
                int totalLemonadePrice;
                int totalPrice;

                totalHamburgerPrice = hamburgerCount * hamburgerPrice;
                totalCokePrice = cokeCount * cokePrice;
                totalWaterPrice = waterCount * waterPrice;
                totalFriesPrice = friesCount * friesPrice;
                totalPizzaPrice = pizzaCount * pizzaPrice;
                totalLemonadePrice = lemonadeCount * lemonadePrice;

                totalPrice = totalHamburgerPrice + totalCokePrice + totalWaterPrice + totalFriesPrice + totalPizzaPrice + totalLemonadePrice;

                Console.WriteLine("***** Adisyon *****");
                Console.WriteLine();
                Console.WriteLine("-----------------------------");
                if (hamburgerCount > 0)
                {
                    Console.WriteLine($"Hamburger -Adet: {hamburgerCount} - Tutar: {totalHamburgerPrice} TL");
                }
                if (cokeCount > 0)
                {
                    Console.WriteLine($"Kola - Adet: {cokeCount} - Tutar: {totalCokePrice} TL");
                }
                if (waterCount > 0)
                {
                    Console.WriteLine($"Su - Adet: {waterCount} - Tutar: {totalWaterPrice} TL");
                }
                if (friesCount > 0)
                {
                    Console.WriteLine($"Kızartmalar - Adet: {friesCount} - Tutar: {totalFriesPrice} TL");
                }
                if (pizzaCount > 0)
                {
                    Console.WriteLine($"Pizza - Adet: {pizzaCount} - Tutar: {totalPizzaPrice} TL");
                }
                if (lemonadeCount > 0)
                {
                    Console.WriteLine($"Lemonade - Adet: {lemonadeCount} - Tutar: {totalLemonadePrice} TL");
                }               
                Console.WriteLine("---------------------------");
                Console.WriteLine($"Toplam Ücret: {totalPrice} TL");


            }

            #endregion

            Console.Read();
        }
    }
}



