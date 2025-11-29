# Unity 3D Dünya - El Kontrolü

3D dünyayı webcam ile el hareketleriyle kontrol eden Unity projesi.

## 🚀 Git'ten Clone Sonrası Kurulum

### 1. Projeyi Açma

1. **Unity Hub'ı açın**
2. **Add** butonuna tıklayın
3. Clone yaptığınız klasörü seçin (`jest` klasörü)
4. Unity 6.0.2 veya uyumlu bir versiyon seçin
5. **Open** butonuna tıklayın

### 2. Unity'nin Projeyi Hazırlaması

Unity ilk açılışta:
- Script'leri compile edecek (birkaç dakika sürebilir)
- Package'ları import edecek
- Library klasörünü oluşturacak

**Bekleyin:** Unity'nin compile işlemini bitirmesini bekleyin (sağ alt köşede progress bar görünecek).

### 3. Console Kontrolü

1. **Window → General → Console** (veya `Ctrl+Shift+C`)
2. **Kırmızı hatalar var mı kontrol edin:**
   - ✅ Hata yoksa → Devam edin
   - ❌ Hata varsa → Hata mesajlarını okuyun ve çözün

### 4. Sahneyi Açma

1. **Project penceresinde:**
   - `Assets/Scenes/SampleScene.unity` dosyasına çift tıklayın
   - VEYA zaten açıksa, sahne doğru yüklenecek

### 5. Sahne Kontrolü

**Hierarchy'de şunlar olmalı:**
- ✅ `World` (Sphere) - 3D dünya
- ✅ `Main Camera` - Ana kamera
- ✅ `Directional Light` - Işık
- ✅ `WebcamController` (Empty GameObject)
- ✅ `HandTracker` (Empty GameObject)
- ✅ `HandTrackingManager` (Empty GameObject)
- ✅ `Canvas` (UI için, opsiyonel)

**Eksikse:**
- `UNITY_KURULUM.md` dosyasındaki adımları takip edin

### 6. Script Kontrolü

**Project penceresinde `Assets/Scripts` klasöründe şunlar olmalı:**
- ✅ `WorldController.cs`
- ✅ `WebcamController.cs`
- ✅ `HandTracker.cs`
- ✅ `SimpleHandTracker.cs`
- ✅ `MediaPipeHandTracker.cs`
- ✅ `HandTrackingManager.cs`

### 7. Component Kontrolü

**Hierarchy'de objeleri seçip Inspector'da kontrol edin:**

1. **World objesi:**
   - `WorldController` component'i ekli olmalı

2. **WebcamController objesi:**
   - `WebcamController` component'i ekli olmalı

3. **HandTracker objesi:**
   - `SimpleHandTracker` VEYA `MediaPipeHandTracker` component'i ekli olmalı

4. **HandTrackingManager objesi:**
   - `HandTrackingManager` component'i ekli olmalı

### 8. İlk Çalıştırma

1. **Play butonuna basın** (üstteki ▶️ butonu)
2. **Webcam izni isteği:**
   - Webcam varsa → İzni verin
   - Webcam yoksa → Console'da "Webcam bulunamadı!" hatası görünecek (normal)

### 9. Webcam Olmadan Test (Opsiyonel)

Webcam yoksa, dünya yine de otomatik dönecektir. El takibi çalışmayacaktır ama 3D dünya görüntüsünü görebilirsiniz.

**Test için:**
- Dünya otomatik dönmeli
- Kamera zoom yapabilmeli (kod ile test edilebilir)

## ⚠️ Sorun Giderme

### Script'ler görünmüyor (Add Component'te yok)

1. **Console'u kontrol edin** - Compile hatası var mı?
2. **Assets → Refresh** (Ctrl+R)
3. **Unity'yi yeniden başlatın**

### Webcam hatası

- **Webcam yoksa:** Normal, hata mesajı görünecek
- **Webcam izni verilmediyse:** Tarayıcı/Windows ayarlarından izin verin
- **Başka program kullanıyorsa:** O programı kapatın

### Dünya görünmüyor

1. **Main Camera'yı kontrol edin:**
   - Position: (0, 0, -5)
   - Background Color: Koyu mavi

2. **World objesini kontrol edin:**
   - Position: (0, 0, 0)
   - Scale: (2, 2, 2)

### Referanslar bağlı değil

- **Sorun değil!** Script'ler otomatik olarak birbirini bulur
- Manuel bağlamak isterseniz: `UNITY_KURULUM.md` dosyasına bakın

## 📚 Detaylı Kurulum

Daha detaylı kurulum bilgisi için `UNITY_KURULUM.md` dosyasına bakın.

## 🎮 Kullanım

1. **Play'e basın**
2. **Webcam izni verin** (varsa)
3. **Kameraya elinizi gösterin**
4. **El hareketleriyle dünyayı kontrol edin:**
   - Sağa/Sola: Elinizi sağa/sola hareket ettirin
   - Yukarı/Aşağı: Elinizi yukarı/aşağı hareket ettirin
   - Zoom: İki elinizi birbirine yaklaştırıp uzaklaştırın

## 📝 Notlar

- **SimpleHandTracker:** Renk tabanlı basit tespit (gerçek el takibi değil)
- **MediaPipeHandTracker:** Gerçek el takibi için MediaPipe Unity Plugin gerekir
- **Webcam olmadan:** Dünya otomatik döner, el takibi çalışmaz

## 🔗 Gerekli Asset'ler

- **MediaPipe Unity Plugin** (opsiyonel, gerçek el takibi için):
  - GitHub: https://github.com/homuler/MediaPipeUnityPlugin
  - Unity Asset Store'da da bulunabilir

