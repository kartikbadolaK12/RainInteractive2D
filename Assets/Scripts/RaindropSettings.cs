using UnityEngine;

public class RaindropSettings : MonoBehaviour
{
    public static RaindropSettings Instance;

    // Slider index: 0 = Small, 1 = Medium, 2 = Large
    [Range(0, 2)]
    public int sizeIndex = 0;

    [Header("Physical Size (mm)")]
    public float smallMM = 0.5f;
    public float mediumMM = 2f;
    public float largeMM = 5f;

    [Header("Visual Scale")]
    public float smallScale = 0.5f;
    public float mediumScale = 1f;
    public float largeScale = 1.5f;

    public float sizeMM =>
        sizeIndex == 0 ? smallMM :
        sizeIndex == 1 ? mediumMM : largeMM;

    public float visualScale =>
        sizeIndex == 0 ? smallScale :
        sizeIndex == 1 ? mediumScale : largeScale;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    // Slider → OnValueChanged(float)
    [System.Obsolete]
    public void SetSize(float value)
    {
        sizeIndex = Mathf.RoundToInt(value);

        Debug.Log(
            $"[Slider] Size: {sizeMM} mm | Scale: {visualScale}"
        );

        foreach (Raindrop drop in FindObjectsOfType<Raindrop>())
        {
            drop.ApplySizeChange();
        }
    }
}
