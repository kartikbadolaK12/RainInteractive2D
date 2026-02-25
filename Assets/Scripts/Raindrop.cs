using UnityEngine;
using UnityEngine.EventSystems;

public class Raindrop : MonoBehaviour, IPointerClickHandler
{
    [Header("UI Movement")]
    public float destroyY = -500f;
    public float uiScale = 100f;

    RectTransform rect;

    float elapsedTime;
    float currentSpeed;
    float consoleTimer;

    Vector2[] speedTable;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        ApplySizeChange();
    }

    // Called on spawn AND when slider changes
    public void ApplySizeChange()
    {
        elapsedTime = 0f;
        consoleTimer = 0f;

        ApplyVisualScale();     // ✅ NEW
        SetupSpeedTable();      // existing
    }

    void ApplyVisualScale()
    {
        float scale = RaindropSettings.Instance.visualScale;
        rect.localScale = Vector3.one * scale;

        Debug.Log("[Raindrop] Applied scale: " + scale);
    }

    void SetupSpeedTable()
    {
        int size = RaindropSettings.Instance.sizeIndex;

        if (size == 0) // SMALL – 0.5 mm
        {
            speedTable = new Vector2[]
            {
                new Vector2(0f, 0f),
                new Vector2(0.5f, 1.2f),
                new Vector2(1.0f, 1.8f),
                new Vector2(1.5f, 2.0f),
                new Vector2(2.0f, 2.0f)
            };
        }
        else if (size == 1) // MEDIUM – 2 mm
        {
            speedTable = new Vector2[]
            {
                new Vector2(0f, 0f),
                new Vector2(0.5f, 2.8f),
                new Vector2(1.0f, 4.7f),
                new Vector2(1.5f, 5.5f),
                new Vector2(2.0f, 5.9f),
                new Vector2(2.5f, 6.0f)
            };
        }
        else // LARGE – 5 mm
        {
            speedTable = new Vector2[]
            {
                new Vector2(0f, 0f),
                new Vector2(0.5f, 4.2f),
                new Vector2(1.0f, 6.8f),
                new Vector2(1.5f, 8.1f),
                new Vector2(2.0f, 8.7f),
                new Vector2(2.5f, 8.9f),
                new Vector2(3.0f, 9.0f)
            };
        }

        Debug.Log("[Raindrop] Speed table set for size index: " + size);
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        currentSpeed = GetSpeedFromTable(elapsedTime);

        rect.anchoredPosition +=
            Vector2.down * currentSpeed * uiScale * Time.deltaTime;

        consoleTimer += Time.deltaTime;
        if (consoleTimer >= 0.5f)
        {
            Debug.Log(
                $"[Raindrop] Size: {RaindropSettings.Instance.sizeMM} mm | " +
                $"Scale: {RaindropSettings.Instance.visualScale} | " +
                $"Speed: {currentSpeed:F2} m/s"
            );
            consoleTimer = 0f;
        }

        if (rect.anchoredPosition.y < destroyY)
            Destroy(gameObject);
    }

    float GetSpeedFromTable(float time)
    {
        for (int i = 0; i < speedTable.Length - 1; i++)
        {
            if (time >= speedTable[i].x && time <= speedTable[i + 1].x)
            {
                float t = Mathf.InverseLerp(
                    speedTable[i].x,
                    speedTable[i + 1].x,
                    time
                );

                return Mathf.Lerp(
                    speedTable[i].y,
                    speedTable[i + 1].y,
                    t
                );
            }
        }

        return speedTable[speedTable.Length - 1].y;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Destroy(gameObject);
    }
}
