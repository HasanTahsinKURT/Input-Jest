using UnityEngine;

/// <summary>
/// Basit el takibi - Renk tabanlı (MediaPipe olmadan test için)
/// Bu basit bir çözüm, gerçek el takibi için MediaPipe Unity Plugin kullanılmalı
/// </summary>
public class SimpleHandTracker : HandTracker
{
    [Header("Basit Tespit Ayarları")]
    [SerializeField] private Color targetColor = new Color(1f, 0.8f, 0.6f); // Ten rengi
    [SerializeField] private float colorTolerance = 0.3f;
    [SerializeField] private int minPixelCount = 100;
    
    private Texture2D frameTexture;

    protected override void ProcessFrame()
    {
        if (webcamController == null || webcamController.CurrentFrame == null)
            return;

        frameTexture = webcamController.CurrentFrame;
        
        // Basit renk tabanlı tespit (gerçek el takibi değil, sadece test için)
        Vector2 handPosition = DetectHandByColor(frameTexture);
        
        if (handPosition.x >= 0 && handPosition.y >= 0)
        {
            // Normalize pozisyon (0-1 arası)
            float normalizedX = handPosition.x / frameTexture.width;
            float normalizedY = handPosition.y / frameTexture.height;
            
            UpdateWorldController(normalizedX, normalizedY);
        }
        else
        {
            if (worldController != null)
            {
                worldController.SetHandDetected(false);
            }
        }
    }

    /// <summary>
    /// Renk tabanlı basit el tespiti (sadece test için)
    /// </summary>
    private Vector2 DetectHandByColor(Texture2D texture)
    {
        Color[] pixels = texture.GetPixels();
        float totalX = 0f;
        float totalY = 0f;
        int count = 0;

        for (int y = 0; y < texture.height; y += 4) // Her 4 pikselde bir kontrol et (performans)
        {
            for (int x = 0; x < texture.width; x += 4)
            {
                int index = y * texture.width + x;
                if (index >= pixels.Length) continue;

                Color pixel = pixels[index];
                
                // Renk benzerliği kontrolü
                float colorDiff = Mathf.Abs(pixel.r - targetColor.r) +
                                 Mathf.Abs(pixel.g - targetColor.g) +
                                 Mathf.Abs(pixel.b - targetColor.b);

                if (colorDiff < colorTolerance)
                {
                    totalX += x;
                    totalY += y;
                    count++;
                }
            }
        }

        if (count >= minPixelCount)
        {
            return new Vector2(totalX / count, totalY / count);
        }

        return new Vector2(-1, -1);
    }
}

