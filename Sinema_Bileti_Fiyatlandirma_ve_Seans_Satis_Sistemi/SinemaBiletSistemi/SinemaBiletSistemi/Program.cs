using System;
namespace SinemaBiletSistemi
{
    internal class Program
    {
        const double Tam_Bilet_Fiyati = 200.00;
        static string[] IzleyiciAdlari = new string[100];
        static string[] SalonKodlari=new string[100];
        static string[] SeansSaatleri=new string[100];
        static double[] BiletTutarlari =new double [100];
        static int BiletSayisi = 0;
       
        static void Main(string[] args)
        {
            Console.WriteLine("Sinema Bileti Fiyatlandırma ve Seans Satış Sistemi");
            bool devam = true;
            while (devam)
            {
                Console.WriteLine("====================");
                Console.WriteLine("SİNEMA BİLETİ FİYATLANDIRMA & SATIŞ SİSTEMİ");
                Console.WriteLine("====================");
                Console.WriteLine("1- Yeni bilet satışı");
                Console.WriteLine("2- Satılan tüm biletleri listele");
                Console.WriteLine("3- İzleyici adına göre bilet ara");
                Console.WriteLine("4- Salon bazlı satışlar");
                Console.WriteLine("5- Toplam satış ve grup indirimi");
                Console.WriteLine("0- Çıkış");
                Console.Write("\nSeçiminiz");
                string secim= Console.ReadLine ();

                switch (secim)
                {
                    case "1":
                        BiletSat();
                        break;
                    case "2":
                        BiletleriListele();
                        break;
                    case "3":
                        BiletAra();
                        break;
                    case "4":
                        SalonBazliSatislar();
                        break;
                    case "5":
                        ToplamSatisRaporu();
                        break;
                    case "0":
                        devam=false;
                        Console.WriteLine("Programdan çıkılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçeraiz seçim! Lütfen 0-5 arası bir değer giriniz.");
                        break;
                }
                if (devam)
                {
                    Console.WriteLine("\n Devam etmek için bir tuşa basın...");
                    Console.ReadKey();
                }
            }
        }

        static void BiletSat()
        {
            Console.WriteLine("\n--- Yeni Bilet Satışı ---");
            Console.Write("İzleyici Adı-Soyadı: ");
            string ad =Console.ReadLine ();
             if(ad== null || ad.Trim()=="" )
            {
                ad = "İsimsiz"; 
            }
            else
            {
                ad=ad.Trim();
            } 

             int yas = 0;
            while (true)
            {
                Console.Write("İzleyici yaşı: ");
                string YasGiris=Console.ReadLine ();
                if(int.TryParse(YasGiris, out yas )&& yas>0 && yas <= 120)
                {
                    break;
                }
                Console.WriteLine("Hatalı giriş! Lütfen 1-120 arasında geçerli bir yaş giriniz.");
            }
            Console.Write ("Salon kodu (S1 / S2 / S3): ");
              string salon=Console.ReadLine ();
            if (salon == null)
            {
                salon = "S1";
            }
            else
            {
                salon=salon.Trim().ToUpper();
            }
            if(salon !="S1" && salon !="S2" && salon != "S3")
            {
                salon = "S1";
            }
            Console.Write("Seans saati (Örneğin: 10:30 veya 18:00): ");
            string seans=Console.ReadLine ();
            if (seans == null)
            {
                seans = "18:00";
            }
            else
            {
                seans = seans.Trim();
            }
            bool SabahSeansiMi = SabahSeansiKontrol(seans);
            double OdenecekTutar = IndirimliFiyatHesapla(yas, SabahSeansiMi);

            IzleyiciAdlari[BiletSayisi] = ad;
            SalonKodlari[BiletSayisi] = salon;
            SeansSaatleri[BiletSayisi] = seans;
            BiletTutarlari[BiletSayisi] = OdenecekTutar;
            BiletSayisi++;

            Console.WriteLine("\nBilet oluşturuldu! Tam fiyat: " + Tam_Bilet_Fiyati.ToString("0.00") + "TL");
            Console.WriteLine("İndirimli ödenecek tutar: " + OdenecekTutar.ToString("0.00") + "TL");
        }

        static bool SabahSeansiKontrol(string seans)
        {
            TimeSpan saat;
            if(TimeSpan.TryParse(seans, out saat))
            {
                TimeSpan limit = new TimeSpan(11, 30, 0);
                return saat < limit;
            }
            return false;
        }

        static double IndirimliFiyatHesapla(int yas, bool SabahSeansiMi)
        {
            double fiyat = Tam_Bilet_Fiyati;
            if (yas < 12)
            {
                fiyat = fiyat - (fiyat * 0.50);
            }
            else if (yas > 60)
            {
                fiyat = fiyat - (fiyat * 0.25);
            }
            if (SabahSeansiMi)
            {
                fiyat = fiyat - (fiyat * 0.20);
            }
            return fiyat;
        }
        //Bu metot indirimli bilet fiyatını hesaplar.
        static void BiletleriListele()
        {
            Console.WriteLine("\n--- Satılan Tüm Biletler ---");
            if (BiletSayisi == 0)
            {
                Console.WriteLine("Henüz bilet satışı yapılmadı.");
                return;
            }
            for(int i= 0; i< BiletSayisi; i++)
            {
                Console.WriteLine((i + 1) + ". İzleyici: " + IzleyiciAdlari[i] + " | Salon: " + SalonKodlari[i] + " | Seans: " + SeansSaatleri[i] + " | Tutar: " + BiletTutarlari[i].ToString("0.00") + "TL");
            }
        }

        static void BiletAra()
        {
            Console.WriteLine("\n--- İzleyici Adına Göre Arama ---");
            Console.Write("Aranacak isim: ");
            string aranan = Console.ReadLine();
            if (aranan == null)
            {
                aranan = "";
            }
            else
            {
                aranan = aranan.Trim().ToLower();
            }
            bool bulundu=false;
            for(int i= 0; i < BiletSayisi; i++)
            {
                if (IzleyiciAdlari[i].ToLower().Contains(aranan))
                {
                    Console.WriteLine("Bulundu -> " + IzleyiciAdlari[i] + " | Salon: " + SalonKodlari[i] + " | Seans: " + SeansSaatleri[i] + " | " + BiletTutarlari[i].ToString("0.00") + "TL");
                    bulundu = true;
                }
            }
            if (!bulundu)
            {
                Console.WriteLine("Aradığınız isime ait bilet bulunamadı!");
            }
        }

        static void SalonBazliSatislar()
        {
            Console.WriteLine("\n--- Salon Bazlı Satış Durumu ---");
            string[] salonlar = new string[] { "S1", "S2", "S3" };
            foreach (string s in salonlar)
            {
                double toplam = 0;
                int adet = 0;
                for (int i = 0; i < BiletSayisi; i++)
                {
                    if (SalonKodlari[i]==s)
                    {
                        toplam = toplam + BiletTutarlari[i];
                        adet++;
                    }
                }
                Console.WriteLine("Salon " + s + ": " + adet + "bilet | Toplam Satış: " + toplam.ToString("0.00") + "TL");
            }
        }

        static double ToplamSatislar (int index)
        {
            if (index >= BiletSayisi)
            {
                return 0;
            }
            return BiletTutarlari[index] + ToplamSatislar(index + 1);
        }
        static void ToplamSatisRaporu()
        {
            Console.WriteLine("\n--- Toplam Satış ve Grup İndirimi ---");
            if (BiletSayisi == 0)
            {
                Console.WriteLine("Hesaplanacak bilet bulunmuyor.");
                return;
            }
            double toplam = ToplamSatislar(0);
            Console.WriteLine("Toplam satılan bilet: " + BiletSayisi);
            Console.WriteLine("Toplam satış tutarı: " + toplam.ToString("0.00") + "TL");

            if (BiletSayisi >= 5)
            {
                double GrupIndirimi = toplam * 0.10;
                Console.WriteLine("Grup indirimi (%10): -" + GrupIndirimi.ToString("0.00") + "TL");
                Console.WriteLine("Net Tutar: " + (toplam - GrupIndirimi).ToString("0.00") + "TL");
            }
        }
    }
}
