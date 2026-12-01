# NYP
Nyp dersi için labda ve devamında yazdığımız kodlar. 

## Lab2 
Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?

Hafta 1'de tek bir Cihaz sınıfı vardı ve cihazın türünü CihazTuru enum'u ile tutuyorduk. Hafta 2'de Cihaz sınıfını abstract yaptım, içinde sadece bütün cihazlarda ortak olan Kimlik, Ad ve AcikMi kaldı. Tür artık sınıfın kendisinden belli olduğu için enum'u ve Tur alanını sildim, onun yerine her sınıf TurAdi() ile kendi türünü yazıyor.

Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?

Çünkü artık her cihazın kendine ait bir özelliği var. Lambanın parlaklığı, klimanın hedef sıcaklığı var ama güvenlik sisteminde ikisi de yok. Hepsi tek sınıfta olsaydı mesela güvenlik sisteminde de parlaklık alanı olurdu, bu da anlamsız olurdu. Ayrı sınıf olunca her cihaz sadece kendi özelliğini tutuyor.

IAyarlanabilir neden yalnızca lamba ve klimada kullanıldı?

Çünkü ayar yapılabilen cihazlar sadece lamba ve klima, güvenlik sistemi sadece açılıp kapatılıyor. Güvenlik sistemine de verseydik içi boş bir Ayarla metodu yazmak zorunda kalırdık. Cihaz ayarlarken de cihaz IAyarlanabilir mi diye bakıyoruz, değilse ayarlanamaz diyoruz.
