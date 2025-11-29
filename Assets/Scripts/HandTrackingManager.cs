using UnityEngine;

/// <summary>
/// Ana yönetim scripti - Tüm sistemleri birleştirir
/// </summary>
public class HandTrackingManager : MonoBehaviour
{
    [Header("Component Referansları")]
    [SerializeField] private WebcamController webcamController;
    [SerializeField] private WorldController worldController;
    [SerializeField] private HandTracker handTracker;
    
    [Header("UI Referansları (Opsiyonel)")]
    [SerializeField] private Component statusText; // Text veya TextMeshPro
    [SerializeField] private Component startButton; // Button component
    [SerializeField] private Component stopButton; // Button component
    
    [Header("Otomatik Başlatma")]
    [SerializeField] private bool autoStart = true;

    void Start()
    {
        // Referansları bul
        if (webcamController == null)
            webcamController = FindFirstObjectByType<WebcamController>();
        
        if (worldController == null)
            worldController = FindFirstObjectByType<WorldController>();
        
        if (handTracker == null)
            handTracker = FindFirstObjectByType<HandTracker>();

        // UI butonları (opsiyonel - UI paketi yüklü değilse çalışmaz)
        // Butonları Inspector'dan manuel olarak bağlayabilirsiniz
        SetupButton(startButton, StartTracking);
        SetupButton(stopButton, StopTracking);

        // Otomatik başlat
        if (autoStart)
        {
            Invoke(nameof(StartTracking), 1f);
        }
    }

    void Update()
    {
        UpdateStatus();
    }

    public void StartTracking()
    {
        if (webcamController == null || !webcamController.IsWebcamReady)
        {
            UpdateStatusText("Webcam hazır değil!");
            return;
        }

        if (handTracker != null)
        {
            handTracker.StartTracking();
            UpdateStatusText("El takibi aktif - Elinizi kameraya gösterin");
        }
    }

    public void StopTracking()
    {
        if (handTracker != null)
        {
            handTracker.StopTracking();
            UpdateStatusText("El takibi durduruldu");
        }
    }

    private string lastStatusMessage = "";
    
    private void UpdateStatus()
    {
        if (webcamController == null) return;

        // Sadece durum değiştiğinde mesaj gönder (her frame spam yapmasın)
        string currentStatus = webcamController.IsWebcamReady 
            ? "Webcam hazır" 
            : "Webcam başlatılıyor...";
        
        if (currentStatus != lastStatusMessage)
        {
            UpdateStatusText(currentStatus);
            lastStatusMessage = currentStatus;
        }
    }

    private void SetupButton(Component button, System.Action action)
    {
        if (button == null || action == null) return;
        
        // Reflection ile onClick event'ini bul ve listener ekle
        try
        {
            var onClickField = button.GetType().GetField("onClick", 
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (onClickField != null)
            {
                var onClick = onClickField.GetValue(button);
                var addListenerMethod = onClick.GetType().GetMethod("AddListener");
                if (addListenerMethod != null)
                {
                    addListenerMethod.Invoke(onClick, new object[] { action });
                }
            }
        }
        catch
        {
            // UI paketi yüklü değilse veya button farklı bir tipse, sessizce geç
        }
    }

    private void UpdateStatusText(string message)
    {
        if (statusText != null)
        {
            // Text property'sini reflection ile set et
            try
            {
                var textProperty = statusText.GetType().GetProperty("text");
                if (textProperty != null)
                {
                    textProperty.SetValue(statusText, message);
                }
            }
            catch
            {
                // UI paketi yüklü değilse veya text farklı bir tipse, sessizce geç
            }
        }
        Debug.Log($"Status: {message}");
    }
}

