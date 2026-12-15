# NYP
Nyp dersi için labda ve devamında yazdığımız kodlar. 

## Lab2 
Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?

Hafta 1'de tek bir Cihaz sınıfı vardı ve cihazın türünü CihazTuru enum'u ile tutuyorduk. Hafta 2'de Cihaz sınıfını abstract yaptım, içinde sadece bütün cihazlarda ortak olan Kimlik, Ad ve AcikMi kaldı. Tür artık sınıfın kendisinden belli olduğu için enum'u ve Tur alanını sildim, onun yerine her sınıf TurAdi() ile kendi türünü yazıyor.

Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?

Çünkü artık her cihazın kendine ait bir özelliği var. Lambanın parlaklığı, klimanın hedef sıcaklığı var ama güvenlik sisteminde ikisi de yok. Hepsi tek sınıfta olsaydı mesela güvenlik sisteminde de parlaklık alanı olurdu, bu da anlamsız olurdu. Ayrı sınıf olunca her cihaz sadece kendi özelliğini tutuyor.

IAyarlanabilir neden yalnızca lamba ve klimada kullanıldı?

Çünkü ayar yapılabilen cihazlar sadece lamba ve klima, güvenlik sistemi sadece açılıp kapatılıyor. Güvenlik sistemine de verseydik içi boş bir Ayarla metodu yazmak zorunda kalırdık. Cihaz ayarlarken de cihaz IAyarlanabilir mi diye bakıyoruz, değilse ayarlanamaz diyoruz.

## Lab3

**CihazYoneticisi neden oluşturuldu?**

Hafta 2'de Program sınıfı hem menüyü yönetiyordu hem de cihaz listesini tutup cihaz açma, kapatma, ayarlama gibi işleri yapıyordu, yani her şey tek sınıftaydı. CihazYoneticisi'ni oluşturup cihazlarla ilgili işleri ona verdim, Program'da sadece menü kaldı.

**CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?**

Çünkü bildirimler şimdilik konsola yazılıyor ama ileride SMS gibi başka bir yöntem eklenebilir. CihazYoneticisi direkt KonsolBildirimServisi'ni kullansaydı SMS'e geçince onu da değiştirmek gerekirdi. O yüzden sadece IBildirimServisi'ni biliyor, mesajın nereye gittiği onu ilgilendirmiyor.

**Bildirim servisi neden constructor üzerinden verilmektedir?**

CihazYoneticisi servisi kendi içinde new ile oluştursaydı yine KonsolBildirimServisi'ne bağlı kalırdı. Servisi Main'de oluşturup constructor'a veriyoruz, başka bir servis kullanmak istersek sadece Main'de değiştirmek yetiyor.

**Kullanılan SOLID prensipleri nelerdir?**

- Single Responsibility: Her sınıfın tek işi var. Program menüyü, CihazYoneticisi cihaz işlemlerini, KonsolBildirimServisi bildirimi yönetiyor. Lamba, Klima ve GuvenlikSistemi de bildirim göndermiyor, sadece kendi durumlarını tutuyor.
- Open/Closed: Yeni bir bildirim yöntemi eklemek için IBildirimServisi'ni kullanan yeni bir sınıf yazmak yetiyor, eski koda dokunmak gerekmiyor.
- Liskov Substitution: Lamba, Klima ve GuvenlikSistemi, Cihaz yerine kullanılabiliyor. Hepsi tek bir "List'Cihaz'" içinde duruyor.
- Interface Segregation: Ayarlama ayrı bir IAyarlanabilir interface'inde, böylece güvenlik sistemi kullanmadığı bir Ayarla metodunu yazmak zorunda kalmıyor.
- Dependency Inversion: CihazYoneticisi KonsolBildirimServisi'ne değil IBildirimServisi'ne bağlı, servis de dışarıdan veriliyor.



## Lab4

**Projenin amacı**

Bu projede amacımız bir evdeki cihazları konsoldan yönetmek. Evde lamba, klima ve güvenlik sistemi olduğunu varsayıyoruz. Kullanıcı bunları ayrı ayrı ya da isterse senaryolarla beraber yönetebiliyor.

**Temel özellikler**

- Cihaz ekleme, listeleme, açma ve kapatma yapabiliyoruz.
- Lambanın parlaklığını 1 ila 100 arasında, klimanın sıcaklığını 16 derece ile 30 derece arasında ayarlayabiliyoruz.
- Evden Çıkış senaryosuna sahibiz. Bu senaryoyu kullanıcı evden çıkacağı zaman konsoldan seçiyor ve biz de lambaları ve klimaları kapatıyoruz. Güvenlik sistemini ise açıyoruz.
- Gece senaryosuna sahibiz. Burada da lambaları kapatıp klimaları açıyoruz. Oda sıcaklığına yakın olsun diye 22 derece varsaydık. Ayrıca uyurken güvenlik sistemini de açık tutuyoruz.
- Yapılan işlemleri islem_gecmisi.txt adlı bir dosyaya kaydediyoruz ve böylece ileride ne yaptığımızı hatırlayabiliyoruz. Ayrıca menüden bunu görebiliyoruz.
- Hatalı girişlerde program kapanmıyor. Gerekli önlemleri aldık.

**Kullanılan OOP kavramları**

- Soyutlama: Cihaz abstract bir sınıf olarak yazıldı ve ortak özellikleri tutuyor. Ayrıca interface'ler kullanıldı ve bunlar sırasıyla ISenaryo, IBildirimServisi, IKayitServisi ve IAyarlanabilir.
- Kalıtım: Burada Cihaz base class olarak seçildi. Lamba, Klima ve GuvenlikSistemi ondan miras aldı.
- Kapsülleme: Hata yapma şansını düşürmek için kullanıldı. AcikMi, Parlaklik ve HedefSicaklik dışarıdan direkt değiştirilemiyor. Değiştirmek için Ac, Kapat ve Ayarla metotlarını kullanmak gerekiyor.
- Çok biçimlilik: BilgileriGoster her cihazda var ama lambada parlaklığı, klimada sıcaklığı da yazıyor. Senaryolarda da kullandık. Hepsini Calistir ile çalıştırıyoruz ama her biri farklı iş yapıyor.

**Kullanılan SOLID prensipleri**

- Single Responsibility: Her sınıfa tek iş vermeye çalıştık. Program menüyle, CihazYoneticisi cihazlarla, DosyaKayitServisi ise dosyayla uğraşıyor. Cihaz sınıflarının içinde dosya işlemi yapmadık.
- Open/Closed: Yeni bir senaryo eklemek istersek ISenaryo'yu kullanan yeni bir sınıf yazıp Main'deki listeye ekliyoruz. CihazYoneticisi'ne dokunmamıza gerek kalmıyor.
- Liskov Substitution: Lamba, Klima ve GuvenlikSistemi'ni Cihaz yerine kullanabiliyoruz. Zaten hepsini aynı listede tutuyoruz.
- Interface Segregation: Ayarlama işini ayrı bir interface'e koyduk. Güvenlik sisteminin ayarlanacak bir şeyi yok, o yüzden ona Ayarla metodu yazmadık.
- Dependency Inversion: CihazYoneticisi direkt KonsolBildirimServisi'ne ve DosyaKayitServisi'ne bağlı değil, onların interface'lerine bağlı. Hangisinin kullanılacağını Main'de seçip constructor ile veriyoruz.

**Program nasıl çalıştırılır?**

Bilgisayarda .NET 10 SDK kurulu olması gerekiyor. Lab4.cs dosyasının olduğu klasörde terminali açıp şunu yazıyoruz:

```
dotnet run Lab4.cs
```

Sonra menüden yapmak istediğimiz işlemin numarasını giriyoruz. islem_gecmisi.txt dosyası ilk işlemde aynı klasörde kendisi oluşuyor.
