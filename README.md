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

**Final kontrolü**

1. Lambayı açıp parlaklığını %70 yaptık.
<img width="800" height="914" alt="1-lamba-70" src="https://github.com/user-attachments/assets/b33f6642-a92c-4c15-b6ce-0d7da8ca909f" />

2. Klimayı açıp sıcaklığını 22 derece yaptık.
<img width="800" height="816" alt="2-klima-22" src="https://github.com/user-attachments/assets/03f63c0c-e473-471d-adbf-4001ede8b051" />

3. Klimaya 35 girmeyi denedik, kabul etmedi ve 22 derecede kaldı.
<img width="800" height="1122" alt="3-klima-35-olmadi" src="https://github.com/user-attachments/assets/beaf2545-53e3-4bbb-aab7-a7c84bee9a26" />

4. Lambayı kapatıp tekrar açtık, parlaklık %70 kaldı.
<img width="800" height="1152" alt="4-lamba-kapat-ac" src="https://github.com/user-attachments/assets/5caa76eb-a93d-4b91-8a41-7c256b11765b" />

5. Evden Çıkış senaryosunu çalıştırdık.
<img width="800" height="566" alt="5-evden-cikis" src="https://github.com/user-attachments/assets/7ef718b3-3fcd-419c-880a-3647defb2233" />

6. Lamba ve klima kapandı, güvenlik sistemi açıldı.
<img width="800" height="600" alt="6-cihaz-durumlari" src="https://github.com/user-attachments/assets/373dcbc9-5477-4344-adba-b66f5ca8f6b4" />

7. İşlem geçmişine baktık.
<img width="800" height="396" alt="7-islem-gecmisi" src="https://github.com/user-attachments/assets/b93b0fc5-c20d-408b-a6b1-0496febed210" />

8. Programı kapatıp tekrar açtık, eski kayıtlar duruyor.
<img width="800" height="934" alt="8-yeniden-acinca" src="https://github.com/user-attachments/assets/5d2f71ed-a064-41bc-a05c-d54c058893e6" />
