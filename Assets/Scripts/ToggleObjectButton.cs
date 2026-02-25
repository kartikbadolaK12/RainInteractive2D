using UnityEngine;

public class ToggleObjectButton : MonoBehaviour
{
    // Call this from Button OnClick()
    public void ToggleObject(GameObject obj)
    {
        if (obj == null)
            return;

        obj.SetActive(!obj.activeSelf);
    }
}
