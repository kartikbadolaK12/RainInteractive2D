using UnityEngine;


public class LineBetweenTwoPoints : MonoBehaviour
{
     public RectTransform pointA;
    public RectTransform pointB;
    public float thickness = 4f;

    RectTransform rect;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    void Update()
    {
        Vector2 a = pointA.anchoredPosition;
        Vector2 b = pointB.anchoredPosition;

        Vector2 dir = b - a;
        float length = dir.magnitude;

        rect.sizeDelta = new Vector2(length, thickness);
        rect.anchoredPosition = a + dir * 0.5f;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        rect.localRotation = Quaternion.Euler(0, 0, angle);
    }
}
