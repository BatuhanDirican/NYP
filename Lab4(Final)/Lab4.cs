using System;
using System.Collections.Generic;
using System.IO;

interface IAyarlanabilir
{
    bool Ayarla(int deger);
    string AyarMetni();
}

interface IBildirimServisi
{
    void Gonder(string mesaj);
}

interface IKayitServisi
{
    void Kaydet(string islem);
    List<string> GecmisiOku();
}

interface ISenaryo
{
    string Ad { get; }
    string Aciklama { get; }
    void Calistir(List<Cihaz> cihazlar);
}

class KonsolBildirimServisi : IBildirimServisi
{
    public void Gonder(string mesaj)
    {
        Console.WriteLine("[Bildirim] " + mesaj);
    }
}

class DosyaKayitServisi : IKayitServisi
{
    private string dosyaYolu;

    public DosyaKayitServisi(string dosyaYolu)
    {
        this.dosyaYolu = dosyaYolu;
    }

    public void Kaydet(string islem)
    {
        File.AppendAllText(dosyaYolu, islem + "\n");
    }

    public List<string> GecmisiOku()
    {
        List<string> kayitlar = new List<string>();

        if (File.Exists(dosyaYolu) == false)
            return kayitlar;

        foreach (string satir in File.ReadAllLines(dosyaYolu))
        {
            kayitlar.Add(satir);
        }

        return kayitlar;
    }
}

abstract class Cihaz
{
    public int Kimlik { get; set; }
    public string Ad { get; set; }
    public bool AcikMi { get; private set; }

    public Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public abstract string TurAdi();

    public bool Ac()
    {
        if (AcikMi == true)
        {
            return false;
        }

        AcikMi = true;
        return true;
    }

    public bool Kapat()
    {
        if (AcikMi == false)
        {
            return false;
        }

        AcikMi = false;
        return true;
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
    public int Parlaklik { get; private set; }

    public Lamba(int kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik = 50;
    }

    public override string TurAdi()
    {
        return "Lamba";
    }

    public bool Ayarla(int deger)
    {
        if (deger < 1 || deger > 100)
        {
            return false;
        }

        Parlaklik = deger;
        return true;
    }

    public string AyarMetni()
    {
        return "parlakligi %" + Parlaklik + " olarak";
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine("Parlaklik: %" + Parlaklik);
    }
}

class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik { get; private set; }

    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public override string TurAdi()
    {
        return "Klima";
    }

    public bool Ayarla(int deger)
    {
        if (deger < 16 || deger > 30)
        {
            return false;
        }

        HedefSicaklik = deger;
        return true;
    }

    public string AyarMetni()
    {
        return HedefSicaklik + " dereceye";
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

class EvdenCikisSenaryosu : ISenaryo
{
    public string Ad
    {
        get { return "Evden Cikis"; }
    }

    public string Aciklama
    {
        get { return "Lambalar ve klimalar kapanir, guvenlik sistemi acilir"; }
    }

    public void Calistir(List<Cihaz> cihazlar)
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz is Lamba || cihaz is Klima)
                cihaz.Kapat();
            else if (cihaz is GuvenlikSistemi)
                cihaz.Ac();
        }
    }
}

class GeceSenaryosu : ISenaryo
{
    public string Ad
    {
        get { return "Gece"; }
    }

    public string Aciklama
    {
        get { return "Lambalar kapanir, klimalar 22 dereceye ayarlanir, guvenlik sistemi acilir"; }
    }

    public void Calistir(List<Cihaz> cihazlar)
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz is Lamba)
                cihaz.Kapat();
            else if (cihaz is Klima)
            {
                Klima klima = (Klima)cihaz;
                klima.Ac();
                klima.Ayarla(22);
            }
            else if (cihaz is GuvenlikSistemi)
                cihaz.Ac();
        }
    }
}

class CihazYoneticisi
{
    private List<Cihaz> cihazlar;
    private IBildirimServisi bildirimServisi;
    private IKayitServisi kayitServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi, IKayitServisi kayitServisi)
    {
        cihazlar = new List<Cihaz>();
        this.bildirimServisi = bildirimServisi;
        this.kayitServisi = kayitServisi;
    }

    private void BildirVeKaydet(string mesaj)
    {
        bildirimServisi.Gonder(mesaj);
        kayitServisi.Kaydet(mesaj);
    }

    public Cihaz CihazBul(int kimlik)
    {
        foreach (Cihaz cihaz in cihazlar)
        {
            if (cihaz.Kimlik == kimlik)
                return cihaz;
        }
        return null;
    }

    public bool CihazEkle(Cihaz yeniCihaz, bool kayitTut)
    {
        if (CihazBul(yeniCihaz.Kimlik) != null)
        {
            Console.WriteLine("Bu kimlik baska bir cihazda kullaniliyor!");
            return false;
        }

        cihazlar.Add(yeniCihaz);

        string mesaj = yeniCihaz.Ad + " eklendi.";
        if (kayitTut)
            BildirVeKaydet(mesaj);
        else
            bildirimServisi.Gonder(mesaj);

        return true;
    }

    public void CihazlariListele()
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

    public void CihazAc(int kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine(kimlik + " kimlikli bir cihaz bulunamadi.");
            return;
        }

        if (cihaz.Ac() == false)
        {
            Console.WriteLine(cihaz.Ad + " zaten acik.");
            return;
        }

        BildirVeKaydet(cihaz.Ad + " acildi.");
    }

    public void CihazKapat(int kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine(kimlik + " kimlikli bir cihaz bulunamadi.");
            return;
        }

        if (cihaz.Kapat() == false)
        {
            Console.WriteLine(cihaz.Ad + " zaten kapali.");
            return;
        }

        BildirVeKaydet(cihaz.Ad + " kapatildi.");
    }

    public Cihaz AyarlanabilirCihazBul(int kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine(kimlik + " kimlikli bir cihaz bulunamadi.");
            return null;
        }

        if (!(cihaz is IAyarlanabilir))
        {
            Console.WriteLine(cihaz.Ad + " ayarlanabilir bir cihaz degil.");
            return null;
        }

        if (cihaz.AcikMi == false)
        {
            Console.WriteLine(cihaz.Ad + " kapali, kapali cihaz ayarlanamaz.");
            return null;
        }

        return cihaz;
    }

    public void CihazAyarla(int kimlik, int deger)
    {
        Cihaz cihaz = AyarlanabilirCihazBul(kimlik);
        if (cihaz == null)
            return;

        IAyarlanabilir ayarlanabilir = (IAyarlanabilir)cihaz;
        if (ayarlanabilir.Ayarla(deger) == false)
        {
            Console.WriteLine("Gecersiz deger. " + cihaz.Ad + " ayari degismedi.");
            return;
        }

        BildirVeKaydet(cihaz.Ad + " " + ayarlanabilir.AyarMetni() + " ayarlandi.");
    }

    public void SenaryoCalistir(ISenaryo senaryo)
    {
        senaryo.Calistir(cihazlar);
        BildirVeKaydet(senaryo.Ad + " senaryosu calistirildi.");
    }
}

class Program
{
    static void Main()
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        IKayitServisi kayitServisi = new DosyaKayitServisi("islem_gecmisi.txt");
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi, kayitServisi);

        List<ISenaryo> senaryolar = new List<ISenaryo>();
        senaryolar.Add(new EvdenCikisSenaryosu());
        senaryolar.Add(new GeceSenaryosu());

        yonetici.CihazEkle(new Lamba(1, "Salon Lambasi"), false);
        yonetici.CihazEkle(new Klima(2, "Salon Klimasi"), false);
        yonetici.CihazEkle(new GuvenlikSistemi(3, "Kapi Alarmi"), false);

        string secim = "";

        while (secim != "0")
        {
            Console.WriteLine();
            Console.WriteLine("--- AKILLI EV ---");
            Console.WriteLine("1 - Cihazlari Listele");
            Console.WriteLine("2 - Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Ac");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("6 - Senaryo Calistir");
            Console.WriteLine("7 - Islem Gecmisini Goster");
            Console.WriteLine("0 - Cikis");
            Console.Write("Secim: ");
            secim = Console.ReadLine();
            Console.WriteLine();

            if (secim == "1")
                yonetici.CihazlariListele();
            else if (secim == "2")
                CihazEkle(yonetici);
            else if (secim == "3")
                CihazAc(yonetici);
            else if (secim == "4")
                CihazKapat(yonetici);
            else if (secim == "5")
                CihazAyarla(yonetici);
            else if (secim == "6")
                SenaryoCalistir(yonetici, senaryolar);
            else if (secim == "7")
                IslemGecmisiniGoster(kayitServisi);
            else if (secim != "0")
                Console.WriteLine("Boyle bir secenek yok.");
        }
    }

    static void CihazEkle(CihazYoneticisi yonetici)
    {
        Console.Write("Kimlik: ");
        string giris = Console.ReadLine();
        int kimlik;
        bool sayiMi = int.TryParse(giris, out kimlik);

        if (sayiMi == false)
        {
            Console.WriteLine("Kimlik sayi olmali.");
            return;
        }

        if (yonetici.CihazBul(kimlik) != null)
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

        yonetici.CihazEkle(yeniCihaz, true);
    }

    static void CihazAc(CihazYoneticisi yonetici)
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

        yonetici.CihazAc(kimlik);
    }

    static void CihazKapat(CihazYoneticisi yonetici)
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

        yonetici.CihazKapat(kimlik);
    }

    static void CihazAyarla(CihazYoneticisi yonetici)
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

        Cihaz cihaz = yonetici.AyarlanabilirCihazBul(kimlik);
        if (cihaz == null)
            return;

        if (cihaz is Lamba)
            Console.Write("Yeni parlaklik degeri (1-100): ");
        else
            Console.Write("Yeni sicaklik degeri (16-30): ");

        string degerGiris = Console.ReadLine();
        int deger;
        bool degerSayiMi = int.TryParse(degerGiris, out deger);

        if (degerSayiMi == false)
        {
            Console.WriteLine("Lutfen sayi girin.");
            return;
        }

        yonetici.CihazAyarla(kimlik, deger);
    }

    static void SenaryoCalistir(CihazYoneticisi yonetici, List<ISenaryo> senaryolar)
    {
        Console.WriteLine("Mevcut senaryolar:");
        for (int i = 0; i < senaryolar.Count; i++)
        {
            Console.WriteLine((i + 1) + " - " + senaryolar[i].Ad + " (" + senaryolar[i].Aciklama + ")");
        }

        Console.Write("Senaryo secimi: ");
        string giris = Console.ReadLine();
        int numara;
        bool sayiMi = int.TryParse(giris, out numara);

        if (sayiMi == false)
        {
            Console.WriteLine("Lutfen sayi girin.");
            return;
        }

        if (numara < 1 || numara > senaryolar.Count)
        {
            Console.WriteLine("Boyle bir senaryo yok.");
            return;
        }

        ISenaryo secilen = senaryolar[numara - 1];
        yonetici.SenaryoCalistir(secilen);
    }

    static void IslemGecmisiniGoster(IKayitServisi kayitServisi)
    {
        List<string> kayitlar = kayitServisi.GecmisiOku();

        if (kayitlar.Count == 0)
        {
            Console.WriteLine("Henuz kayit bulunmuyor.");
            return;
        }

        foreach (string kayit in kayitlar)
        {
            Console.WriteLine(kayit);
        }
    }
}
