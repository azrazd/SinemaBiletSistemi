# Sinema Bileti Fiyatlandırma ve Seans Satış Sistemi
Manisa Celal Bayar Üniversitesi- **BLI 1117 Programlama Temelleri** (2026-2027 Güz Dönemi) ekip projesi.
## Proje Hakkında
C# konsol uygulaması olarak geliştirilen bu sistem, sinema bileti satışı ve fiyatlandırma işlemlerini yönetir:
- **Yaş ve Seans İndirimi:** 12 yaş altı %50, 60 yaş üstü %25, 11:30 öncesi sabah seanslarında ek %20 indirim.
- **Paralel Diziler:** İzleyici adı, salon kodu ('S1','S2','S3'), seans saati ve bilet tutarlarının takibi.
- **Listeleme ve Arama:** Satılan tüm biletleri listeleme ve izleyici adına göre arama ('Contains').
- **Salon Bazlı Rapor:** 'foreach' döngüsü ile salon bazlı bilet adedi ve ciro hesaplama.
- **Toplam Satış ve Grup İndirimi:** Özyinelemeli (recursive) 'ToplamSatislar' metodu ile toplam ciro hesabı ve 5+ bilette %10 grup indirimi.

## Kullanılan Teknolojiler
-C# (.NET) / Visual Studio
-Git & GitHub

## Ekip Üyeleri
- **Nisa Su YAVUZ**
- **Azra Zeynep DEĞİRMENCİ**
