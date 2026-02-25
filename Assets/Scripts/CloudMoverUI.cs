using UnityEngine;

public class CloudMoverUI : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 50f;        // Movement speed
    public float leftX = -500f;      // Left limit (anchoredPosition X)
    public float rightX = 500f;      // Right limit (anchoredPosition X)

    [Header("Optional")]
    public bool randomStartDirection = false;

    private RectTransform rect;
    private int direction = 1; // 1 = right, -1 = left

    void Awake()
    {
        rect = GetComponent<RectTransform>();

        if (randomStartDirection)
            direction = Random.value > 0.5f ? 1 : -1;
    }

    void Update()
    {
        Vector2 pos = rect.anchoredPosition;
        pos.x += direction * speed * Time.deltaTime;
        rect.anchoredPosition = pos;

        // Change direction at limits
        if (pos.x >= rightX)
            direction = -1;
        else if (pos.x <= leftX)
            direction = 1;
    }
}
