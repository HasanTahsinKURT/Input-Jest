using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// El takibi için base class - MediaPipe veya alternatif çözümler için
/// </summary>
public class HandTracker : MonoBehaviour
{
    [Header("Referanslar")]
    [SerializeField] protected WebcamController webcamController;
    [SerializeField] protected WorldController worldController;
    
    [Header("Ayarlar")]
    [SerializeField] private float detectionInterval = 0.033f; // ~30 FPS
    
    protected bool isTracking = false;
    protected float lastDetectionTime = 0f;

    void Start()
    {
        // Referansları bul
        if (webcamController == null)
            webcamController = FindFirstObjectByType<WebcamController>();
        
        if (worldController == null)
            worldController = FindFirstObjectByType<WorldController>();
    }

    void Update()
    {
        if (!isTracking || webcamController == null || !webcamController.IsWebcamReady)
            return;

        // Belirli aralıklarla tespit yap
        if (Time.time - lastDetectionTime >= detectionInterval)
        {
            ProcessFrame();
            lastDetectionTime = Time.time;
        }
    }

    /// <summary>
    /// Her frame'de çağrılır - override edilmeli
    /// </summary>
    protected virtual void ProcessFrame()
    {
        // Alt sınıflarda implement edilecek
    }

    /// <summary>
    /// El takibini başlat
    /// </summary>
    public virtual void StartTracking()
    {
        isTracking = true;
        Debug.Log("El takibi başlatıldı");
    }

    /// <summary>
    /// El takibini durdur
    /// </summary>
    public virtual void StopTracking()
    {
        isTracking = false;
        if (worldController != null)
        {
            worldController.SetHandDetected(false);
        }
        Debug.Log("El takibi durduruldu");
    }

    /// <summary>
    /// El pozisyonunu dünya kontrolüne gönder
    /// </summary>
    protected void UpdateWorldController(float handX, float handY, float handDistance = -1f)
    {
        if (worldController == null) return;

        worldController.SetHandDetected(true);
        worldController.SetRotationFromHandPosition(handX, handY);

        if (handDistance >= 0f)
        {
            worldController.SetZoomFromHandDistance(handDistance);
        }
    }
}

