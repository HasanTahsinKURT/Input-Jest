using UnityEngine;

/// <summary>
/// 3D Dünya rotasyon ve zoom kontrolü
/// </summary>
public class WorldController : MonoBehaviour
{
    [Header("Dünya Ayarları")]
    [SerializeField] private float rotationSpeed = 2f;
    [SerializeField] private float zoomSpeed = 0.5f;
    [SerializeField] private float minZoom = 2f;
    [SerializeField] private float maxZoom = 10f;
    
    [Header("Smooth Ayarları")]
    [SerializeField] private float rotationSmoothing = 0.1f;
    [SerializeField] private float zoomSmoothing = 0.1f;
    
    [Header("Otomatik Dönüş")]
    [SerializeField] private bool autoRotate = true;
    [SerializeField] private float autoRotateSpeed = 10f;
    
    private Transform worldTransform;
    private Camera mainCamera;
    
    private float targetRotationX = 0f;
    private float targetRotationY = 0f;
    private float currentRotationX = 0f;
    private float currentRotationY = 0f;
    
    private float targetZoom = 5f;
    private float currentZoom = 5f;
    
    private bool isHandDetected = false;

    void Start()
    {
        // Dünya transform'unu al (bu script'in bağlı olduğu obje)
        worldTransform = transform;
        
        // Ana kamerayı bul
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindFirstObjectByType<Camera>();
        }
        
        if (mainCamera != null)
        {
            currentZoom = mainCamera.transform.position.z;
            targetZoom = currentZoom;
        }
    }

    void Update()
    {
        if (worldTransform == null) return;

        // Smooth rotasyon
        if (isHandDetected)
        {
            // El tespit edildiğinde hedef rotasyona smooth geçiş
            currentRotationX = Mathf.Lerp(currentRotationX, targetRotationX, rotationSmoothing);
            currentRotationY = Mathf.Lerp(currentRotationY, targetRotationY, rotationSmoothing);
            
            worldTransform.rotation = Quaternion.Euler(currentRotationX, currentRotationY, 0f);
        }
        else if (autoRotate)
        {
            // El tespit edilmediğinde otomatik dönüş
            worldTransform.Rotate(0, autoRotateSpeed * Time.deltaTime, 0, Space.World);
            // Mevcut rotasyonu kaydet
            currentRotationX = worldTransform.eulerAngles.x;
            currentRotationY = worldTransform.eulerAngles.y;
            targetRotationX = currentRotationX;
            targetRotationY = currentRotationY;
        }

        // Smooth zoom
        if (mainCamera != null)
        {
            currentZoom = Mathf.Lerp(currentZoom, targetZoom, zoomSmoothing);
            Vector3 cameraPos = mainCamera.transform.position;
            cameraPos.z = currentZoom;
            mainCamera.transform.position = cameraPos;
        }
    }

    /// <summary>
    /// El pozisyonuna göre rotasyon ayarla (0-1 arası normalize edilmiş değerler)
    /// </summary>
    public void SetRotationFromHandPosition(float handX, float handY)
    {
        isHandDetected = true;
        
        // X: Sağa/Sola rotasyon (0 = sol, 1 = sağ)
        targetRotationY = (handX - 0.5f) * 360f * rotationSpeed;
        
        // Y: Yukarı/Aşağı rotasyon (0 = üst, 1 = alt)
        targetRotationX = (handY - 0.5f) * 180f * rotationSpeed;
        
        // X rotasyonunu sınırla (-90 ile 90 arası)
        targetRotationX = Mathf.Clamp(targetRotationX, -90f, 90f);
    }

    /// <summary>
    /// İki el arası mesafeye göre zoom ayarla (0-1 arası normalize edilmiş mesafe)
    /// </summary>
    public void SetZoomFromHandDistance(float normalizedDistance)
    {
        // Mesafe arttıkça zoom out, azaldıkça zoom in
        targetZoom = Mathf.Lerp(maxZoom, minZoom, normalizedDistance);
    }

    /// <summary>
    /// El tespit durumunu ayarla
    /// </summary>
    public void SetHandDetected(bool detected)
    {
        isHandDetected = detected;
    }

    /// <summary>
    /// Manuel rotasyon ayarla (derece cinsinden)
    /// </summary>
    public void SetRotation(float x, float y)
    {
        targetRotationX = x;
        targetRotationY = y;
    }

    /// <summary>
    /// Manuel zoom ayarla
    /// </summary>
    public void SetZoom(float zoom)
    {
        targetZoom = Mathf.Clamp(zoom, minZoom, maxZoom);
    }
}

