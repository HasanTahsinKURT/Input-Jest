using UnityEngine;
using System.Collections;

/// <summary>
/// Webcam erişimi ve görüntü yakalama için controller
/// </summary>
public class WebcamController : MonoBehaviour
{
    [Header("Webcam Ayarları")]
    [SerializeField] private int requestedWidth = 640;
    [SerializeField] private int requestedHeight = 480;
    [SerializeField] private int requestedFPS = 30;
    
    [Header("UI Referansları (Opsiyonel)")]
    [SerializeField] private Component webcamDisplay; // RawImage veya başka bir component
    
    private WebCamTexture webcamTexture;
    private bool isWebcamReady = false;
    
    public bool IsWebcamReady => isWebcamReady;
    public WebCamTexture WebcamTexture => webcamTexture;
    public Texture2D CurrentFrame { get; private set; }

    void Start()
    {
        StartCoroutine(InitializeWebcam());
    }

    IEnumerator InitializeWebcam()
    {
        // Webcam izni iste
        yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);
        
        if (!Application.HasUserAuthorization(UserAuthorization.WebCam))
        {
            Debug.LogError("Webcam izni verilmedi!");
            yield break;
        }

        // Webcam cihazlarını kontrol et
        if (WebCamTexture.devices.Length == 0)
        {
            Debug.LogError("Webcam bulunamadı!");
            yield break;
        }

        // İlk webcam'i kullan
        string deviceName = WebCamTexture.devices[0].name;
        Debug.Log($"Webcam bulundu: {deviceName}");

        // Webcam texture oluştur
        webcamTexture = new WebCamTexture(deviceName, requestedWidth, requestedHeight, requestedFPS);
        
        // Texture'ı başlat
        webcamTexture.Play();
        
        // Texture hazır olana kadar bekle
        yield return new WaitUntil(() => webcamTexture.width > 16 && webcamTexture.height > 16);
        
        // CurrentFrame texture'ını oluştur
        CurrentFrame = new Texture2D(webcamTexture.width, webcamTexture.height, TextureFormat.RGB24, false);
        
        // UI'da göster (eğer RawImage atanmışsa)
        if (webcamDisplay != null)
        {
            // RawImage için reflection kullan (UI paketi yüklü olmayabilir)
            var textureProperty = webcamDisplay.GetType().GetProperty("texture");
            if (textureProperty != null)
            {
                textureProperty.SetValue(webcamDisplay, webcamTexture);
                
                // Mirror effect için
                var rectTransform = webcamDisplay.GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    rectTransform.localScale = new Vector3(-1, 1, 1);
                }
            }
        }
        
        isWebcamReady = true;
        Debug.Log("Webcam hazır!");
    }

    void Update()
    {
        // Her frame'de texture'ı güncelle
        if (isWebcamReady && webcamTexture != null && webcamTexture.isPlaying)
        {
            CurrentFrame.SetPixels(webcamTexture.GetPixels());
            CurrentFrame.Apply();
        }
    }

    void OnDestroy()
    {
        if (webcamTexture != null)
        {
            webcamTexture.Stop();
            Destroy(webcamTexture);
        }
        
        if (CurrentFrame != null)
        {
            Destroy(CurrentFrame);
        }
    }
}

