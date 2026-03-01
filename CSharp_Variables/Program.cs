using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Kontroller

            bool doubleCalisma = false;
            bool charCalisma = false;
            bool klavyedenVeriCalisma = false;
            bool klavyedenTamSayiCalisma = false;
            bool ondalıklıCalisma = false;
            bool karakterCalisma = false;

            #region Double Değişkenler
            /*Açıklama:
            
            double number;
            Örnek:
            
            number = 4.85;
            Console.WriteLine(number);
            */

            if (doubleCalisma) 
            { 
                string apple, orange, strawberry, potato, tomato;
                apple = "Elma";
                orange = "Portakal";
                strawberry = "Çilek";
                potato = "Patates";
                tomato = "Domates";

                double applePrice, orangePrice, strawberryPrice, potatoPrice, tomatoPrice;

                applePrice = 14.85;
                orangePrice = 20.95;
                strawberryPrice = 45;
                potatoPrice = 9.75;
                tomatoPrice = 6.88;

                Console.WriteLine("***** Fiyat Listesi *****\n");            
                Console.WriteLine($"{"Ürün",-15} {"Miktar (kg)",-10} {"Fiyat (TL)",15}");
                Console.WriteLine("-------------------------------------------");
                Console.WriteLine();

                Console.WriteLine($"{apple,-15} {"1",-10} {applePrice,15:F2}");
                Console.WriteLine($"{orange,-15} {"1",-10} {orangePrice, 15:F2}");
                Console.WriteLine($"{strawberry,-15} {1,-10} {strawberryPrice,15:F2}");
                Console.WriteLine($"{potato,-15} {1,-10} {potatoPrice,15:F2}");
                Console.WriteLine($"{tomato,-15} {1,-10} {tomatoPrice,15:F2}");
            


                double appleGram, orangeGram, strawberryGram, potatoGram, tomatoGram;

                appleGram = 1245;
                orangeGram = 2650;
                strawberryGram = 750;
                potatoGram = 4859;
                tomatoGram = 3745;

                double appleTotalPrice = appleGram * applePrice * 0.001;
                double orangeTotalPrice = orangeGram * orangePrice * 0.001;
                double strawberryTotalPrice = strawberryGram * strawberryPrice * 0.001;
                double potatoTotalPrice = potatoGram * potatoPrice * 0.001;
                double tomatoTotalPrice = tomatoGram * tomatoPrice * 0.001;

                double shoppingTotalPrice = appleTotalPrice + orangeTotalPrice + strawberryTotalPrice + potatoTotalPrice + tomatoTotalPrice;

                Console.WriteLine();    
                Console.WriteLine("***** Adisyon *****\n");

                Console.WriteLine($"{"Ürün",-15} {"Miktar (kg)",-10} {"Fiyat (TL)",15}");
                Console.WriteLine("-------------------------------------------");

                    if (appleGram > 0)
                    {
                        Console.WriteLine($"{"Elma",-15} {appleGram*0.001,-10:F2} {appleTotalPrice,15:F2}");
                    }
                    if (orangeGram > 0)
                    { 
                        Console.WriteLine($"{"Portakal",-15} {orangeGram*0.001,-10:F2} {orangeTotalPrice,15:F2}");
                    }
                    if (strawberryGram > 0)
                    {                
                        Console.WriteLine($"{"Çilek",-15} {strawberryGram*0.001,-10:F2} {strawberryTotalPrice,15:F2}");
                    }
                    if (potatoGram > 0)
                    { 
                        Console.WriteLine($"{"Patates",-15} {potatoGram*0.001,-10:F2} {potatoTotalPrice,15:F2}");
                    }
                    if (tomatoGram > 0)
                    { 
                        Console.WriteLine($"{"Domates",-15} {tomatoGram*0.001, -10:F2} {tomatoTotalPrice,15:F2}");
                    }
                Console.WriteLine();
                Console.WriteLine($"Toplam Fiyat: {shoppingTotalPrice:F2} TL");

            }
            #endregion


            #region Char Değişkenler

            if (charCalisma)
            {
                // Açıklama
                // Sezar Şifreleme: Her karakterin alfabedeki 3 karakter sonrasıyla değişimi ile şifreleme
                // Örnek: ABCDEFGH ---> DEFGHIJK
                // Açıklama örnek:
                // TOPLANTI SAAT 20:00'DE,
                // Bu mesajı şifreli olarak göndermek için her karaktere ayrı ayrı erişim sağlamak gerekiyor
                // Bu nedenle tek tek ele almak gerekir,burada char değişkeni kullanılır string yerine  
                // Normal string " ile tanımlanırken char ' ile tanımlanır.
                //Örnek:
                char symbol;
                symbol = 'a';

                Console.WriteLine(symbol);
            }

            #endregion

            #region Klavyeden Veri Girişleri String Değişkenler

            if (klavyedenVeriCalisma)

            { 

            Console.WriteLine("***** CSharp Hava Yolları Yolcu Bilgisi *****\n");

            string passengerName, passengerSurname, passengerAge, passengerDistrict, passengerCity, passengerID;

            Console.Write("Yolcu Adı: ");
            passengerName = Console.ReadLine();

            Console.Write("Yolcu Soyadı: ");
            passengerSurname = Console.ReadLine();
                        
            Console.Write("Yolcu Yaşı: ");
            passengerAge = Console.ReadLine();

            Console.Write("Yaşadığı İlçe: ");
            passengerDistrict = Console.ReadLine();

            Console.Write("Yaşadığı Şehir: ");
            passengerCity = Console.ReadLine();

            Console.Write("TC Kimlik No: ");
            passengerID = Console.ReadLine();

            const int yolcuBilgiCol1 = -10;
            const int yolcuBilgiCol2 = -10;
            const int yolcuBilgiCol3 = -5;
            const int yolcuBilgiCol4 = -15;
            const int yolcuBilgiCol5 = -15;
            const int yolcuBilgiCol6 = -15;

            Console.WriteLine();
            Console.WriteLine("Yolcu Bilgileri");
            Console.WriteLine("-------------------------------------------------------------------------");
            Console.WriteLine($"{"Adı",yolcuBilgiCol1} {"Soyadı",yolcuBilgiCol2} {"Yaşı",yolcuBilgiCol3} {"Yaşadığı İlçe",yolcuBilgiCol4} {"Yaşadığı Şehir",yolcuBilgiCol5} {"TC Kimlik No",yolcuBilgiCol6}");
            Console.WriteLine("-------------------------------------------------------------------------");
            Console.WriteLine($"{passengerName,yolcuBilgiCol1} {passengerSurname,yolcuBilgiCol2} {passengerAge,yolcuBilgiCol3} {passengerDistrict,yolcuBilgiCol4} {passengerCity,yolcuBilgiCol5} {passengerID,yolcuBilgiCol6}");
           
            }

            #endregion


            #region Klavyeden Tam Sayı Girişleri ve Dönüşümler


            // Açıklama
            // ABC12D, buradaki 12 harfleri sayısal veri değil alfabetik veri, sayısal karşılığı yok o yüzden string veri tipi kullanılır

            if (klavyedenTamSayiCalisma)
            {

                int shoesPrice, computerPrice, chairPrice, tvPrice;
                shoesPrice = 1000;
                computerPrice = 20000;
                chairPrice = 5000;
                tvPrice = 4000;

                int shoesCount, computerCount, chairCount, tvCount;

                Console.Write("Alınan Ayakkabı Sayısı: ");
                shoesCount = int.Parse(Console.ReadLine());

                Console.Write("Alınan Bilgisayar Sayısı: ");
                computerCount = int.Parse(Console.ReadLine());

                Console.Write("Alınan Sandalye Sayısı: ");
                chairCount = int.Parse(Console.ReadLine());

                Console.Write("Alınan Televizyon Sayısı: ");
                tvCount = int.Parse(Console.ReadLine());

                int totalPrice = shoesCount * shoesPrice + computerCount * computerPrice + chairPrice * chairCount + tvPrice * tvCount;

                Console.WriteLine($"Toplam ücret: {totalPrice} TL");

            }

            #endregion

            #region Klavyeden Ondalıklı Sayı İşlemler
            if (ondalıklıCalisma)
            {


                double exam1, exam2, exam3, result;
                Console.Write("Lütfen 1. Sınav Notunu Giriniz:");
                exam1 = double.Parse(Console.ReadLine());

                Console.Write("Lütfen 2. Sınav Notunu Giriniz:");
                exam2 = double.Parse(Console.ReadLine());

                Console.Write("Lütfen 3. Sınav Notunu Giriniz:");
                exam3 = double.Parse(Console.ReadLine());

                result = (exam1 + exam2 + exam3) / 3;
                Console.WriteLine();
                Console.WriteLine($"Sınav Ortalamanız: {result:F2}");
            }

            #endregion

            #region Klavyeden Karakter Girişleri

            if (karakterCalisma)
            {
                char gender;
                Console.WriteLine("Lütfen cinsiyet seçiniz: ");
                gender = char.Parse(Console.ReadLine());

                Console.WriteLine("Seçtiğiniz Cinsiyet: " + gender);
            }
            #endregion

            Console.Read();

        }
    }
}
