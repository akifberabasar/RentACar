using RentACar;

namespace RentACar
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Araba araba1 = new Araba("Honda", "Civic 1.5 EX", 1993, 4000000, 4, "Otomatik");
            ElektrikliAraba elektrikliAraba = new ElektrikliAraba("Tesla", "Model Y", 2025, 20000000, 75, 450);
            Motor motor1 = new Motor("Honda", "CBR", 2021, 125000);

            // Araçları listede biirşeltirdim
            List<Arac> araclar = new List<Arac> { araba1, elektrikliAraba, motor1 };

            foreach (var arac in araclar)
            {
                Console.WriteLine("==========");
                Console.WriteLine($"Araç Tipi: {arac.AracTipiGetir()}");
                arac.AracBilgileriniGoster();



                double kira7Gun = arac.KiraUcretiHesapla(7);
                Console.WriteLine($"7 Günlük Kira Ücreti: {kira7Gun:F2}");

                if (arac is ElektrikliAraba eAraba) // is tür kontrlü için kullanıldı yardım alındı
                {
                    eAraba.BataryaDurumunuGoster();
                    eAraba.SarjSuresiHesapla(3);
                }
            }

            //// Elektrikli aracın batarya bilgisi ve şarj süresi
            //Console.WriteLine("==========");
            //Console.WriteLine("Elektrikli Araç Bilgileri:");
            //elektrikliAraba.BataryaDurumunuGoster();
            //elektrikliAraba.SarjSuresiHesapla(3);
            //Console.WriteLine("==========");

            Console.WriteLine("Tüm araç işlemleri tamamlandı.");
        }
    }

    interface IElektrikliArac
    {
        public double BataryaKapasitesi { get; set; }
        public double MaksimumMenzil { get; set; }

        public void BataryaDurumunuGoster();
        public void SarjSuresiHesapla(double sure);

    }

    abstract class Arac
    {
        public string Marka { get; set; }
        public string Model { get; set; }
        public int Yil { get; set; }
        public double Fiyat { get; set; }

        public Arac(string marka, string model, int yil, double fiyat) // Arac yapıcı metodu (constructor)
        {
            Marka = marka;
            Model = model;
            Yil = yil;
            Fiyat = fiyat;
        }

        public virtual void GenelBilgiYazdir() // bilgi yazdırma fonksiyonu
        {
            Console.WriteLine($"Marka: {Marka}, Model: {Model}, Yıl: {Yil}, Fiyat: {Fiyat}");
        }

        public abstract double KiraUcretiHesapla(int gun);
        public abstract void AracBilgileriniGoster();
        public abstract string AracTipiGetir();
    }

    class Araba : Arac
    {
        public int kapiSayisi { get; set; }
        public string vites { get; set; }

        public double kira = 100; // Günlük kira ücreti
        public Araba(string marka, string model, int yil, double fiyat, int kapiSayisi, string vites) : base(marka, model, yil, fiyat)
        {
            this.kapiSayisi = kapiSayisi;
            this.vites = vites;



            // Kira ücreti hesaplama: Günlük kira × gün sayısı × 1.10 (hizmet bedeli)
        }

        public override double KiraUcretiHesapla(int gun)
        {
            Console.WriteLine("Kiralama Ücreti: " + 100);
            return kira * gun * 1.1;
        }

        public override void AracBilgileriniGoster()
        {
            Console.WriteLine($"Marka: {Marka}, Model: {Model}, Yıl: {Yil}, Fiyat: {Fiyat}");
        }

        public override string AracTipiGetir()
        {
            return "Normal Araba";
        }
    }

    class ElektrikliAraba : Arac, IElektrikliArac
    {
        public double kira = 200;
        public int sure = 3;
        public double BataryaKapasitesi { get; set; }
        public double MaksimumMenzil { get; set; }

        public ElektrikliAraba(string marka, string model, int yil, double fiyat,
            double bataryaKapasitesi, double maksimumMenzil)
            : base(marka, model, yil, fiyat)
        {
            BataryaKapasitesi = bataryaKapasitesi;
            MaksimumMenzil = maksimumMenzil;
        }

        public override double KiraUcretiHesapla(int gun)
        {
            double toplam = kira * gun * 0.95;
            Console.WriteLine("Kiralama Ücreti: " + 200);
            return toplam;
        }

        public override void AracBilgileriniGoster()
        {
            GenelBilgiYazdir();
            Console.WriteLine($"Batarya Kapasitesi: {BataryaKapasitesi} kWh");
            Console.WriteLine($"Maksimum Menzil: {MaksimumMenzil} km");
        }

        public override string AracTipiGetir()
        {
            return "Araba Tipi:Elektrikli Araba";
        }

        public void BataryaDurumunuGoster()
        {
            Console.WriteLine("Batarya Durumu: %60");
        }

        public void SarjSuresiHesapla(double sure)
        {
            Console.WriteLine($"Şarj Süresi: {BataryaKapasitesi / 10 * sure} saat");
        }
    }


    class Motor : Arac
    {
        public int kira = 50;
        public int MotorHacmi { get; set; }
        public bool CantaVarMi;

        public Motor(string marka, string model, int yil, double fiyat) : base(marka, model, yil, fiyat)
        {
        }

        public override double KiraUcretiHesapla(int gun)
        {
            Console.WriteLine("Çantalı mı? (Evet/Hayır)");
            string cevap = Console.ReadLine();

            double toplam = kira * gun;

            switch (cevap.ToLower())
            {
                case "evet":
                    CantaVarMi = true;
                    Console.WriteLine("Çanta var, günlük ücrete 50 TL eklenecek.");
                    toplam += 50;
                    break;

                case "hayır":
                    CantaVarMi = false;
                    toplam = toplam;
                    break;

                default:
                    Console.WriteLine("Yanıt hatalı,çanta verilmeyecek");
                    CantaVarMi = false;
                    break;
            }

            Console.WriteLine("Kiralama Ücreti(Çantalıysa 50 tl eklenşr): " + 50);

            return toplam;
        }
        public override void AracBilgileriniGoster()
        {
            Console.WriteLine($"Marka: {Marka}, Model: {Model}, Yıl: {Yil}, Fiyat: {Fiyat}");
        }

        public override string AracTipiGetir()
        {
            return "Araç Tipi: Motor";
        }
    }
}
