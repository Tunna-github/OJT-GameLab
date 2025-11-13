using UnityEngine;

public class PaperBoxScript : MonoBehaviour
{
    private Collider2D currentCollider2D;
    private Vector3 originalScale;
    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("Paper")) {
            Debug.Log("Paper entered the box!");

            originalScale = collision.gameObject.transform.localScale;
            Debug.Log("Original Scale: " + originalScale);
            collision.gameObject.transform.localScale = new Vector3(3f, 1f, 1f);

            currentCollider2D = collision;
        }
    }
    
    private void OnTriggerStay2D(Collider2D collision) {
        if (collision.CompareTag("Paper")) {
            Debug.Log("Paper is inside the box!");

            PaperTesting paperTesting = collision.gameObject.GetComponent<PaperTesting>();
            if (!paperTesting.IsDragging()) {
                Destroy(collision.gameObject);
                Debug.Log("Paper return!");
            }
        }
    }

    private void OnMouseUp() {
        OnTriggerStay2D(currentCollider2D);
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if (collision.CompareTag("Paper")) {
            Debug.Log("Paper exited the box!");
            collision.gameObject.transform.localScale = originalScale;
            currentCollider2D = null;
            originalScale = Vector3.zero;
        }
    }   
}
