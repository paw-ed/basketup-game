using UnityEngine;

public class InputTest : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            Debug.Log("Mouse button down");

        if (Input.GetMouseButton(0))
            Debug.Log("Mouse button held");

        if (Input.GetMouseButtonUp(0))
            Debug.Log("Mouse button up");
    }
}
