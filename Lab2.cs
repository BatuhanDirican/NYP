using System;
using System.Collections.Generic;

interface IAyarlanabilir
{
    void Ayarla(int deger);
}

abstract class Cihaz
{
    public int Kimlik { get; set; }
    public string Ad { get; set; }
    public bool AcikMi { get; set; }

    public Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public abstract string TurAdi();

    public void Ac()
    {
        if (AcikMi == true)
        {
            Console.WriteLine(Ad + " zaten acik.");
        }
        else
        {
            AcikMi = true;
            Console.WriteLine(Ad + " acildi.");
        }
    }

    public void Kapat()
    {
        if (AcikMi == false)
        {
            Console.WriteLine(Ad + " zaten kapali.");
        }
        else
        {
            AcikMi = false;
            Console.WriteLine(Ad + " kapatildi.");
        }
    }

    public virtual void BilgileriGoster()
    {
        Console.WriteLine("Kimlik: " + Kimlik);
        Console.WriteLine("Ad: " + Ad);
        Console.WriteLine("Tur: " + TurAdi());

        if (AcikMi)
            Console.WriteLine("Durum: Acik");
        else
            Console.WriteLine("Durum: Kapali");
    }
}

class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; set; }

    public Lamba(int kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik = 50;
    }

    public override string TurAdi()
    {
        return "Lamba";
    }

    public void Ayarla(int deger)
    {
        if (deger < 1 || deger > 100)
        {
            Console.WriteLine("Parlaklik 1-100 arasinda olmali. Mevcut deger korundu: %" + Parlaklik);
            return;
        }

        Parlaklik = deger;
        Console.WriteLine(Ad + " parlakligi %" + Parlaklik + " olarak ayarlandi.");
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine("Parlaklik: %" + Parlaklik);
    }
}

class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik { get; set; }

    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public override string TurAdi()
    {
        return "Klima";
    }

    public void Ayarla(int deger)
    {
        if (deger < 16 || deger > 30)
        {
            Console.WriteLine("Sicaklik 16-30 derece arasinda olmali. Mevcut deger korundu: " + HedefSicaklik + " derece");
            return;
        }

        HedefSicaklik = deger;
        Console.WriteLine(Ad + " hedef sicakligi " + HedefSicaklik + " derece olarak ayarlandi.");
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine("Hedef sicaklik: " + HedefSicaklik + " derece");
    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
    {
    }

    public override string TurAdi()
    {
        return "Guvenlik Sistemi";
    }
}

class Program
{
    static void Main()
    {
        List<Cihaz> cihazlar = new List<Cihaz>();
        cihazlar.Add(new Lamba(1, "Salon Lambasi"));
        cihazlar.Add(new Klima(2, "Salon Klimasi"));
        cihazlar.Add(new GuvenlikSistemi(3, "Kapi Alarmi"));

        string secim = "";

        while (secim != "0")
        {
            Console.WriteLine();
            Console.WriteLine("--- AKILLI EV ---");
            Console.WriteLine("1. Cihazlari listele");
            Console.WriteLine("2. Yeni cihaz ekle");
            Console.WriteLine("3. Cihaz ac");
            Console.WriteLine("4. Cihaz kapat");
            Console.WriteLine("5. Cihaz ayarla");
            Console.WriteLine("0. Cikis");
            Console.Write("Secim: ");
            secim = Console.ReadLine();
            Console.WriteLine();

            if (secim == "1")
                CihazlariListele(cihazlar);
            else if (secim == "2")
                CihazEkle(cihazlar);
            else if (secim == "3")
                CihazAc(cihazlar);
            else if (secim == "4")
                CihazKapat(cihazlar);
            else if (secim == "5")
                CihazAyarla(cihazlar);
            else if (secim != "0")
                Console.WriteLine("Boyle bir secenek yok.");
        }
    }

    static Cihaz CihazBul(List<Cihaz> cihazlar, int kimlik)
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz.Kimlik == kimlik)
                return cihaz;
        }
        return null;
    }

    static void CihazlariListele(List<Cihaz> cihazlar)
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Daha hicbir cihaz giris yapilmadi");
            return;
        }
        foreach (Cihaz cihaz in cihazlar)
        {
            cihaz.BilgileriGoster();
            Console.WriteLine("-----------");
        }
    }

    static void CihazEkle(List<Cihaz> cihazlar)
    {
        Console.WriteLine("Kimlik: ");
        string giris = Console.ReadLine();
        int kimlik;
        bool sayiMi = int.TryParse(giris, out kimlik);

        if (sayiMi == false)
        {
            Console.WriteLine("Kimlik sayi olmali.");
            return;
        }

        if (CihazBul(cihazlar, kimlik) != null)
        {
            Console.WriteLine("Bu kimlik baska bir cihazda kullaniliyor!");
            return;
        }

        Console.Write("Ad: ");
        string ad = Console.ReadLine();

        Console.WriteLine("1 - Lamba");
        Console.WriteLine("2 - Klima");
        Console.WriteLine("3 - Guvenlik Sistemi");
        Console.Write("Tur: ");
        string turSecim = Console.ReadLine();

        Cihaz yeniCihaz;
        if (turSecim == "1")
            yeniCihaz = new Lamba(kimlik, ad);
        else if (turSecim == "2")
            yeniCihaz = new Klima(kimlik, ad);
        else if (turSecim == "3")
            yeniCihaz = new GuvenlikSistemi(kimlik, ad);
        else
        {
            Console.WriteLine("Gecersiz tur secildi.");
            return;
        }

        cihazlar.Add(yeniCihaz);
        Console.WriteLine(ad + " eklendi.");
    }

    static void CihazAc(List<Cihaz> cihazlar)
    {
        Console.Write("Acmak istediginiz cihazin kimligi: ");
        string giris = Console.ReadLine();
        int kimlik;
        bool sayiMi = int.TryParse(giris, out kimlik);

        if (sayiMi == false)
        {
            Console.WriteLine("Lutfen sayi girin.");
            return;
        }

        Cihaz cihaz = CihazBul(cihazlar, kimlik);
        if (cihaz == null)
            Console.WriteLine(kimlik + " kimlikli bir cihaz bulunamadi.");
        else
            cihaz.Ac();
    }

    static void CihazKapat(List<Cihaz> cihazlar)
    {
        Console.Write("Kapatmak istediginiz cihazin kimligi: ");
        string giris = Console.ReadLine();
        int kimlik;
        bool sayiMi = int.TryParse(giris, out kimlik);

        if (sayiMi == false)
        {
            Console.WriteLine("Lutfen sayi girin.");
            return;
        }

        Cihaz cihaz = CihazBul(cihazlar, kimlik);
        if (cihaz == null)
            Console.WriteLine(kimlik + " kimlikli bir cihaz bulunamadi.");
        else
            cihaz.Kapat();
    }

    static void CihazAyarla(List<Cihaz> cihazlar)
    {
        Console.Write("Ayarlamak istediginiz cihazin kimligi: ");
        string giris = Console.ReadLine();
        int kimlik;
        bool sayiMi = int.TryParse(giris, out kimlik);

        if (sayiMi == false)
        {
            Console.WriteLine("Lutfen sayi girin.");
            return;
        }

        Cihaz cihaz = CihazBul(cihazlar, kimlik);
        if (cihaz == null)
        {
            Console.WriteLine(kimlik + " kimlikli bir cihaz bulunamadi.");
            return;
        }

        if (!(cihaz is IAyarlanabilir))
        {
            Console.WriteLine(cihaz.Ad + " ayarlanabilir bir cihaz degil.");
            return;
        }

        if (cihaz.AcikMi == false)
        {
            Console.WriteLine(cihaz.Ad + " kapali, kapali cihaz ayarlanamaz.");
            return;
        }

        if (cihaz is Lamba)
            Console.Write("Yeni parlaklik degeri: ");
        else
            Console.Write("Yeni sicaklik degeri: ");

        string degerGiris = Console.ReadLine();
        int deger;
        bool degerSayiMi = int.TryParse(degerGiris, out deger);

        if (degerSayiMi == false)
        {
            Console.WriteLine("Lutfen sayi girin.");
            return;
        }

        IAyarlanabilir ayarlanabilir = (IAyarlanabilir)cihaz;
        ayarlanabilir.Ayarla(deger);
    }
}
// commit'i güncellemek için yorum satırı eklendi. 
