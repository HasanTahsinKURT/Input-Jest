# Unity 3D Dünya - El Kontrolü Kurulum Rehberi

## 📋 Gereksinimler

- Unity 2021.3 veya üzeri (Unity 6.0.2 kullanılıyor)
- Webcam (opsiyonel - webcam olmadan da dünya otomatik döner)
- Windows/Mac/Linux

## 🔄 Git Clone Sonrası Hızlı Başlangıç

Eğer projeyi Git'ten clone yaptıysanız:

1. **Unity Hub'da projeyi açın:**
   - Unity Hub → Add → Clone yaptığınız klasörü seçin
   - Unity 6.0.2 veya uyumlu versiyon seçin
   - Open

2. **Unity'nin compile etmesini bekleyin:**
   - İlk açılışta script'ler compile edilecek (birkaç dakika)
   - Sağ alt köşede progress bar görünecek

3. **Console'u kontrol edin:**
   - Window → General → Console (Ctrl+Shift+C)
   - Kırmızı hata var mı kontrol edin

4. **Sahneyi açın:**
   - Project → Assets/Scenes/SampleScene.unity (zaten açık olabilir)

5. **Play'e basın:**
   - Webcam varsa izin verin
   - Webcam yoksa dünya yine de otomatik dönecek

**Detaylı kurulum için aşağıdaki adımları takip edin.**

## 🚀 Adım Adım Kurulum

### 1. Sahne Hazırlığı

1. Unity'de `Assets/Scenes/SampleScene.unity` dosyasını açın
2. Hierarchy'de mevcut objeleri temizleyin (isteğe bağlı)

### 2. 3D Dünya Oluşturma

1. **Hierarchy'de sağ tık → 3D Object → Sphere**
   - İsmini `World` yapın
   - Scale: (2, 2, 2)
   - Position: (0, 0, 0)

2. **Material oluşturun:**
   - Assets klasöründe sağ tık → Create → Material
   - İsmini `WorldMaterial` yapın
   - Albedo rengini mavi yapın (#4A90E2)
   - World objesine sürükleyip bırakın

3. **Işıklandırma:**
   - Hierarchy'de sağ tık → Light → Directional Light
   - Rotation: (50, -30, 0)

4. **Kamera ayarları:**
   - Main Camera'yı seçin
   - Position: (0, 0, -5)
   - Background Color: Koyu mavi (#000011)

### 3. Scriptleri Ekleme

1. **World objesine script ekle:**
   - World objesini seçin
   - Inspector'da Add Component → `WorldController`

2. **Boş GameObject oluştur:**
   - Hierarchy'de sağ tık → Create Empty
   - İsmini `WebcamController` yapın
   - Add Component → `WebcamController`

3. **El takibi için boş GameObject:**
   - Hierarchy'de sağ tık → Create Empty
   - İsmini `HandTracker` yapın
   - Add Component → `SimpleHandTracker` (basit test için)
   - VEYA `MediaPipeHandTracker` (MediaPipe asset yüklendikten sonra)

4. **Yönetici GameObject:**
   - Hierarchy'de sağ tık → Create Empty
   - İsmini `HandTrackingManager` yapın
   - Add Component → `HandTrackingManager`

### 4. Referansları Bağlama (Opsiyonel)

**Not:** Script'ler otomatik olarak gerekli component'leri bulur (`FindFirstObjectByType` kullanır). 
Manuel bağlama opsiyoneldir ama önerilir (daha hızlı ve güvenilir).

**Manuel bağlama yapmak isterseniz:**

1. **HandTrackingManager'ı seçin:**
   - Inspector'da Webcam Controller alanına: `WebcamController` objesini sürükleyin
   - World Controller alanına: `World` objesini sürükleyin
   - Hand Tracker alanına: `HandTracker` objesini sürükleyin

2. **HandTracker'ı seçin:**
   - Inspector'da Webcam Controller alanına: `WebcamController` objesini sürükleyin
   - World Controller alanına: `World` objesini sürükleyin

**Manuel bağlama yapmazsanız:** Script'ler otomatik olarak sahnedeki ilgili component'leri bulacaktır.

### 5. UI Oluşturma (Opsiyonel)

1. **Canvas oluştur:**
   - Hierarchy'de sağ tık → UI → Canvas

2. **Status Text:**
   - Canvas altında sağ tık → UI → Text - TextMeshPro
   - İsmini `StatusText` yapın
   - Anchor: Top Left
   - Position: (20, -20, 0)
   - Text: "Başlatılıyor..."

3. **Butonlar (opsiyonel):**
   - Canvas altında sağ tık → UI → Button - TextMeshPro
   - İsmini `StartButton` yapın
   - Text: "Başlat"

4. **HandTrackingManager'da UI referanslarını bağla:**
   
   **Adım adım:**
   1. Hierarchy'de `HandTrackingManager` objesini seçin
   2. Inspector penceresinde `Hand Tracking Manager` component'ini bulun
   3. `UI Referansları (Opsiyonel)` bölümünü genişletin
   4. **Status Text** alanına:
      - Hierarchy'den `StatusText` objesini sürükleyip bırakın
      - VEYA Status Text alanının yanındaki küçük daireye tıklayın → `StatusText` objesini seçin
   5. **Start Button** alanına:
      - Hierarchy'den `StartButton` objesini sürükleyip bırakın
      - VEYA Start Button alanının yanındaki küçük daireye tıklayın → `StartButton` objesini seçin
   6. **Stop Button** varsa aynı şekilde bağlayın
   
   **Not:** UI referansları opsiyoneldir. Bağlamazsanız script yine çalışır ama UI güncellemeleri görünmez.

### 6. Webcam UI (Opsiyonel)

1. **Canvas altında RawImage oluştur:**
   - Canvas altında sağ tık → UI → Raw Image
   - İsmini `WebcamDisplay` yapın
   - Anchor: Top Right
   - Position: (-20, -20, 0)
   - Width: 320, Height: 240

2. **WebcamController'da bağla:**
   
   **Adım adım:**
   1. Hierarchy'de `WebcamController` objesini seçin
   2. Inspector penceresinde `Webcam Controller` component'ini bulun
   3. `UI Referansları (Opsiyonel)` bölümünü genişletin
   4. **Webcam Display** alanına:
      - Hierarchy'den `WebcamDisplay` objesini sürükleyip bırakın
      - VEYA Webcam Display alanının yanındaki küçük daireye tıklayın → `WebcamDisplay` objesini seçin
   
   **Not:** Webcam görüntüsünü UI'da görmek istiyorsanız bu referansı bağlamalısınız.

## 🎯 MediaPipe Unity Plugin Kurulumu (İleri Seviye)

### Seçenek 1: MediaPipe Unity Plugin (Önerilen)

1. **Asset Store'dan indir:**
   - Unity Asset Store'da "MediaPipe Unity Plugin" ara
   - VEYA GitHub'dan: https://github.com/homuler/MediaPipeUnityPlugin

2. **Asset'i import et:**
   - Package Manager → My Assets → Import

3. **MediaPipeHandTracker kullan:**
   - HandTracker objesindeki `SimpleHandTracker` scriptini kaldır
   - `MediaPipeHandTracker` scriptini ekle
   - MediaPipeHandTracker.cs dosyasındaki yorumları kaldır ve gerekli kodu ekle

### Seçenek 2: OpenCV for Unity

1. **Asset Store'dan indir:**
   - "OpenCV for Unity" ara ve indir

2. **Hand detection için OpenCV kullan**

### Seçenek 3: Basit Çözüm (Test İçin)

- `SimpleHandTracker` scripti renk tabanlı basit bir tespit yapar
- Gerçek el takibi için MediaPipe önerilir

## 🎮 Kullanım

1. **Play butonuna basın**
2. Webcam izni isteğini onaylayın
3. Kameraya elinizi gösterin
4. El hareketleriyle dünyayı kontrol edin:
   - **Sağa/Sola:** Elinizi sağa/sola hareket ettirin
   - **Yukarı/Aşağı:** Elinizi yukarı/aşağı hareket ettirin
   - **Zoom:** İki elinizi birbirine yaklaştırıp uzaklaştırın

## ⚙️ Ayarlar

### WorldController Ayarları:
- **Rotation Speed:** Rotasyon hızı (varsayılan: 2)
- **Zoom Speed:** Zoom hızı (varsayılan: 0.5)
- **Min/Max Zoom:** Zoom sınırları (varsayılan: 2-10)
- **Rotation Smoothing:** Rotasyon yumuşatma (varsayılan: 0.1)
- **Auto Rotate:** El tespit edilmediğinde otomatik dönüş

### HandTracker Ayarları:
- **Detection Interval:** Tespit aralığı (varsayılan: 0.033s = ~30 FPS)

## 🐛 Sorun Giderme

### Webcam çalışmıyor:
- Webcam iznini kontrol edin
- Başka bir uygulama webcam'i kullanıyor olabilir
- WebcamController'da device name'i kontrol edin

### El tespit edilmiyor:
- Işığı kontrol edin
- Kameraya daha yakın durun
- SimpleHandTracker kullanıyorsanız, ten rengi ayarlarını değiştirin
- MediaPipe kullanıyorsanız, confidence değerlerini düşürün

### Dünya dönmüyor:
- WorldController scriptinin World objesine eklendiğinden emin olun
- Referansların doğru bağlandığını kontrol edin

## 📝 Notlar

- İlk çalıştırmada webcam izni istenecektir
- SimpleHandTracker sadece test amaçlıdır, gerçek el takibi için MediaPipe önerilir
- Performans için detection interval'i ayarlayabilirsiniz

## 🔗 Faydalı Linkler

- MediaPipe Unity Plugin: https://github.com/homuler/MediaPipeUnityPlugin
- Unity WebCamTexture: https://docs.unity3d.com/ScriptReference/WebCamTexture.html
- Three.js (Web versiyonu için): https://threejs.org/

