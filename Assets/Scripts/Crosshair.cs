using UnityEngine;

public class Crosshair : MonoBehaviour
{
    void Awake()
    {
        Cursor.visible = false;
    }
    void Update()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = mousePosition;
    }
}
