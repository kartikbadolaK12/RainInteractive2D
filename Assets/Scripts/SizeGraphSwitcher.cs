using UnityEngine;

public class SizeGraphSwitcher : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   [Header("Objects to Toggle")]
    public GameObject smallObject;
    public GameObject mediumObject;
    public GameObject largeObject;
       public GameObject smallObjectGraph;
    public GameObject mediumObjectGraph;
    public GameObject largeObjectGraph;

    // Slider → OnValueChanged(float)
    public void OnSizeChanged(float value)
    {
        int index = Mathf.RoundToInt(value);

        // Disable all first
        smallObject.SetActive(false);
        mediumObject.SetActive(false);
        largeObject.SetActive(false);

        // Enable based on slider
        if (index == 0)
        {
                 smallObject.SetActive(true);
                 smallObjectGraph.SetActive(false);
                 mediumObjectGraph.SetActive(false);
                 largeObjectGraph.SetActive(false);
        }
       
        else if (index == 1)
        {
            mediumObjectGraph.SetActive(false);
            smallObjectGraph.SetActive(false);
            largeObjectGraph.SetActive(false);
             mediumObject.SetActive(true);
            
        }
           
        else if (index == 2)
        {
            largeObjectGraph.SetActive(false);
            smallObjectGraph.SetActive(false);
            mediumObjectGraph.SetActive(false);
            largeObject.SetActive(true);
        }
            
    }
}
