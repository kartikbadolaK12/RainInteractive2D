using UnityEngine;

public class RainManager : MonoBehaviour
{
    [Header("Rain Settings")]
    public GameObject rainDropPrefab;
    public RectTransform rainParent;
    public float spawnRate = 0.8f; // slower for testing
    public float spawnXMin = -600f;
    public float spawnXMax = 600f;
    public float spawnY = 400f;

    float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnRainDrop();
            timer = 0f;
        }
    }

    void SpawnRainDrop()
    {
        Vector2 spawnPos = new Vector2(
            Random.Range(spawnXMin, spawnXMax),
            spawnY
        );

        GameObject drop = Instantiate(rainDropPrefab, rainParent);
        drop.GetComponent<RectTransform>().anchoredPosition = spawnPos;
    }
}
