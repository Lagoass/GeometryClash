using UnityEngine;

public class Crosshair : MonoBehaviour
{
    // Simples script para fazer o crosshair seguir o mouse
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
