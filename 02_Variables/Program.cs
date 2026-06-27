using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace _02_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            #region Double Variables


            //// TL sembolünü yapbilmek için yazmamız gereken kod
            //Console.OutputEncoding = Encoding.UTF8;


            ////double number;

            ////number = 4.85;
            ////console.writeline(number);

            //Console.WriteLine("------------------------------------------------------");
            //Console.WriteLine("***** Fiyat Listesi *****");
            //Console.WriteLine();

            //double applePrice, orangePrice, strawberryPrice,potatoPrice,tomatoPrice;

            //applePrice = 14.85;
            //orangePrice = 20.95;
            //strawberryPrice = 18.46;
            //potatoPrice = 5.57;
            //tomatoPrice = 9.29;

            //Console.WriteLine("---- Elma Birim Fiyatı: " + applePrice + " ₺");
            //Console.WriteLine("---- Portakal Birim Fiyatı: " + orangePrice + " ₺");
            //Console.WriteLine("---- Çilek Birim Fiyatı: " + strawberryPrice + " ₺");
            //Console.WriteLine("---- Patates Birim Fiyatı: " + potatoPrice + " ₺");
            //Console.WriteLine("---- Domates Birim Fiyatı: " + tomatoPrice + " ₺");
            //Console.WriteLine("------------------------------------------------------");


            //double appleGram, orangeGram, strawberryGram, potatoGram, tomatoGram;

            //appleGram = 1.245;
            //orangeGram = 2.690;
            //strawberryGram = 0.750;
            //potatoGram = 4.832;
            //tomatoGram = 3.745;

            //double appleTotalPrice = appleGram * applePrice;
            //double orangeTotalPrice = orangeGram * orangeGram;
            //double strawberryTotalPrice = strawberryGram * strawberryPrice;
            //double potatoTotalPrice = potatoGram * potatoPrice;
            //double tomatoTotalPrice = tomatoGram * tomatoGram;

            //double shoppingTotalPrice = appleTotalPrice + orangeTotalPrice + strawberryTotalPrice + potatoTotalPrice + tomatoTotalPrice;

            ////Console.WriteLine();
            ////Console.WriteLine("------------------------------------------------------");
            ////Console.WriteLine("***** Hesap *****");
            ////Console.WriteLine("Elmanın Toplam Fiyatı: " + appleTotalPrice + " ₺");
            ////Console.WriteLine("Portakal Toplam Fiyatı: " + orangeTotalPrice + " ₺");
            ////Console.WriteLine("Çilek Toplam Fiyatı: " + strawberryTotalPrice + " ₺");
            ////Console.WriteLine("Patates Toplam Fiyatı: " + potatoTotalPrice + " ₺");
            ////Console.WriteLine("Domates Toplam Fiyatı: " + tomatoTotalPrice + " ₺");
            ////Console.WriteLine("Ödenecek Toplam Hesap: " + shoppingTotalPrice + " ₺");
            ////Console.WriteLine("------------------------------------------------------");

            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine("-----------------------------------------------------------");
            //Console.WriteLine("***** Hesap *****");

            //Console.WriteLine("Alınan Ürün: Elma - " + "Birim Fİyat: " + applePrice + " ₺" + " - Gramaj: " + appleGram + " - Toplam Tutar: " + appleTotalPrice + " ₺");

            //Console.WriteLine("Alınan Ürün: Domates - " + "Birim Fİyat: " + orangePrice + " ₺" + " - Gramaj: " + orangeGram + " - Toplam Tutar: " + appleTotalPrice + " ₺");

            //Console.WriteLine("Alınan Ürün: Domates - " + "Birim Fİyat: " + orangePrice + " ₺" + " - Gramaj: " + strawberryGram + " - Toplam Tutar: " + strawberryTotalPrice + " ₺");

            //Console.WriteLine("Alınan Ürün: Patates - " + "Birim Fİyat: " + potatoPrice + " ₺" + " - Gramaj: " + potatoGram + " - Toplam Tutar: " + potatoTotalPrice + " ₺");

            //Console.WriteLine("Alınan Ürün: Domates - " + "Birim Fİyat: " + tomatoPrice + " ₺" + " - Gramaj: " + tomatoGram + " - Toplam Tutar: " + tomatoTotalPrice + " ₺");

            //Console.WriteLine();

            //Console.WriteLine("Ödenecek Toplam Hesap: " + shoppingTotalPrice + " ₺");



            //Console.WriteLine("-----------------------------------------------------------");



            #endregion

            #region Char Varşables

            //ABCDEFGH
            //DEF.....
            //TOPLANTI SAAT 20:00'DE
            // char değişken ' bunla tanımlanır


            //char symbol;
            //symbol = 'a';
            //Console.WriteLine(symbol);





            #endregion

            #region Klavyeden Veri Girişleri String Değişkenler

            //Console.WriteLine("***** Csharp Hava Yolları Yolcu Bilgisi ***** ");
            //Console.WriteLine();

            //string passengerName, passengerSurname, passengerDistrict, passengerCity, passengerAge, passengerIdentityNumber;

            //Console.Write("Yolcu Adı: ");
            //passengerName = Console.ReadLine();

            //Console.Write("Yolcu Soyadı: ");
            //passengerSurname = Console.ReadLine();

            //Console.Write("İlçe Bilgisi: ");
            //passengerDistrict = Console.ReadLine();

            //Console.Write("Şehir Bilgisi: ");
            //passengerCity = Console.ReadLine();

            //Console.Write("Yolcu Yaşı: ");
            //passengerAge = Console.ReadLine();

            //Console.Write("Yolcu T.C. Kimlik Numarası: ");
            //passengerIdentityNumber = Console.ReadLine();


            //Console.WriteLine("-----------------------------");
            //Console.WriteLine("***** YOLCU BİLGİLERİ *****");
            //Console.WriteLine("Yolcu: " + passengerName + passengerSurname);
            //Console.WriteLine("Adres: " + passengerDistrict + "/" + passengerCity);
            //Console.WriteLine("Yaş: " + passengerAge);
            //Console.WriteLine("Kimlik Bilgisi: " + passengerIdentityNumber);
            //Console.WriteLine();
            //Console.WriteLine("***** İYİ YOLCULUKLAR *****");




            #endregion

            #region Klavyenden Tam Sayı Girişleri ve Dönüşümler

            //int shoesPrice, computerPrice, chairPrice, tvPrice;
            //shoesPrice = 1000;
            //computerPrice = 40000;
            //chairPrice = 2000;
            //tvPrice = 50000;

            //int shoesCount, computerCount, chairCount, tvCount;

            //Console.WriteLine("***** MediaMark Alınanlar Uygulaması *****");

            //Console.Write("Lütfen Aldığınız Ayakkabı Sayısını Giriniz: ");
            //shoesCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen Aldığınız Bilgisayar Sayısını Giriniz:");
            //computerCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen Aldığınız Sandalye Sayısını Giriniz:");
            //chairCount = int.Parse(Console.ReadLine());

            //Console.Write("Lütfen Aldığınız Televizyon Sayısını Giriniz:");
            //tvCount = int.Parse(Console.ReadLine());

            //int totalPrice = shoesCount * shoesPrice + computerPrice * computerCount + chairPrice * chairCount + tvPrice * tvCount;

            //Console.WriteLine("-------------------------------------------");
            //Console.WriteLine("Toplam Ödenecek Tutar: " + totalPrice);
            #endregion

            #region Klavyeden Ondalıklı Sayı İşlemler

            //double exam1, exam2, exam3, result;

            //Console.Write("Lütfen 1.sınav notunu giriniz: ");
            //exam1 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 2.sınav notunu giriniz: ");
            //exam2 = double.Parse(Console.ReadLine());

            //Console.Write("Lütfen 3.sınav notunu giriniz: ");
            //exam3 = double.Parse(Console.ReadLine());

            //result = (exam1 + exam2 + exam3) / 3;

            //Console.WriteLine();
            //Console.WriteLine("Sınav ortalamanız: " + result);
            #endregion

            #region Klavyeden Karekter Girişleri

            //char gender;
            //Console.Write("Lütfen Cinsiyet Seçiniz: ");
            //gender = char.Parse(Console.ReadLine());

            //Console.WriteLine("Seçtiğiniz Cinsiyet: " + gender);

            #endregion

            Console.Read();
        }
    }
}
