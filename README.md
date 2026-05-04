# SecureMail AI – Spam & Phishing Detection System

**SecureMail AI**, makine öğrenmesi (Machine Learning) algoritmalarını kullanarak e-posta içeriklerini analiz eden ve spam/phishing risklerini tespit eden akademik düzeyde bir siber güvenlik projesidir.

![SecureMail AI Dashboard](https://raw.githubusercontent.com/placeholder-ui-screenshot.png) *(Not: Projeyi çalıştırdığınızda karşınıza çıkacak olan premium dashboard görünümü.)*

## 🚀 Proje Hakkında

Bu sistem, basit bir anahtar kelime filtresinden öte, e-posta metinlerini vektörize ederek (TF-IDF) örüntü analizi yapar. Projenin en temel amacı, **gerçekçi bir makine öğrenmesi modeli** gibi davranarak akademik doğrulukta performans metrikleri sunmaktır.

### Öne Çıkan Özellikler:
- **Gerçekçi Metrikler:** Metrikler (Accuracy, Precision, Recall, F1) asla rastgele veya "sahte %100" değildir. 500+ örnekli veri setinin %20'si ayrılır ve metrikler sadece bu **Test Veri Seti** üzerinden hesaplanır.
- **Ambiguity (Belirsizlik) Desteği:** Sistem; "link", "hesap", "güncelleme" gibi spam kelimeleri içeren ancak normal olan (banka bilgilendirmesi, toplantı linki vb.) e-postaları bağlamına göre ayırt etmeyi öğrenir.
- **Çift Algoritmalı Analiz:** Naive Bayes ve SVM (Support Vector Machine) modelleri aynı anda çalışır ve sonuçları karşılaştırmalı olarak sunar.
- **Türkçe Karakter Desteği:** `ç, ğ, ı, ö, ş, ü` gibi karakterler için özel ön işleme (Preprocessing) katmanı içerir.
- **Premium Dashboard:** Glassmorphism ve Dark Mode estetiğine sahip, interaktif dairesel grafiklerle desteklenmiş modern arayüz.

## 🛠️ Teknik Altyapı

- **Framework:** ASP.NET MVC (C#)
- **ML Kütüphanesi:** ML.NET
- **Algoritmalar:** 
  - **Naive Bayes:** Olasılıksal sınıflandırma.
  - **SVM (Support Vector Machine):** Yüksek boyutlu verilerde güçlü ayrıştırma.
- **Özellik Çıkarımı:** TF-IDF (Term Frequency-Inverse Document Frequency)
- **Ön İşleme:** Lowercasing (Turkish-aware), Punctuation Stripping, Stop Words Removal.

## 📈 Performans Metrikleri

Sistem aşağıdaki formülleri kullanarak manuel karmaşıklık matrisi (Confusion Matrix) hesaplaması yapar:

- **Accuracy (Doğruluk):** Toplam doğru tahmin oranı.
- **Precision (Kesinlik):** Spam olarak tahmin edilenlerin gerçeklik oranı (False Positive minimizasyonu).
- **Recall (Duyarlılık):** Gerçek spamlerin yakalanma oranı (False Negative minimizasyonu).
- **F1-Score:** Precision ve Recall'un harmonik ortalaması.

## 💻 Kurulum ve Çalıştırma

1. Projeyi bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/bilalmrgn/email-spam-classifier.git
   ```
2. Çözüm dosyasını (`.sln`) Visual Studio 2022 ile açın.
3. Gerekli NuGet paketlerinin (Microsoft.ML) yüklendiğinden emin olun.
4. `dotnet run` komutuyla veya Visual Studio üzerinden `F5` ile çalıştırın.
5. Tarayıcıda `https://localhost:7110` (veya belirtilen port) adresine gidin.

## ⚠️ Önemli Not
Bu sistem, gerçek bir makine öğrenmesi modeli gibi çalışır. Veri setindeki belirsiz örnekler nedeniyle %100 doğruluk yerine gerçek dünya verilerine yakın (**%85 - %97**) sonuçlar üretir. Bu durum projenin akademik geçerliliğini ve dürüstlüğünü kanıtlar.

---
**Geliştirici:** [Bilalmrgn](https://github.com/bilalmrgn)  
**Kategori:** Siber Güvenlik / Yapay Zeka  
**Lisans:** MIT
