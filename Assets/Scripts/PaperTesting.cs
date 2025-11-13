using UnityEngine;

public class PaperTesting : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Vector3 offset;
    private bool dragging = false;

    void OnMouseDown() {
        // Calculate offset between mouse and sprite position
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = transform.position.z;
        offset = transform.position - mousePos;
        dragging = true;
    }


    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnMouseDrag() {
        //Debug.Log("Dragging the paper!");
        if (dragging) {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = transform.position.z;
            transform.position = mousePos + offset;
        }
    }

    public bool IsDragging() {
        return dragging;
    }

    private void OnMouseUp() {
        dragging = false;
    }
}
