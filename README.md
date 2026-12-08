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
- Liskov Substitution: Lamba, Klima ve GuvenlikSistemi, Cihaz yerine kullanılabiliyor. Hepsi tek bir "List<Cihaz>" içinde duruyor.
- Interface Segregation: Ayarlama ayrı bir IAyarlanabilir interface'inde, böylece güvenlik sistemi kullanmadığı bir Ayarla metodunu yazmak zorunda kalmıyor.
- Dependency Inversion: CihazYoneticisi KonsolBildirimServisi'ne değil IBildirimServisi'ne bağlı, servis de dışarıdan veriliyor.
