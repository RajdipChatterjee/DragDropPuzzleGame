using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PuzzlePiece : MonoBehaviour
{
    [SerializeField]private AudioSource AudioSource;
    [SerializeField] private AudioClip pickupClip, dropClip;
    private bool isDragging = false;
    private Vector2 offset;
    private Vector2 originalPosition;

    private void Awake()
    {
        originalPosition = (Vector2)transform.position;
    }

    public void Update()
    {
        if (!isDragging) return;
        transform.position = GetMousePosition() - offset;
    }

    private void OnMouseDown()
    {
        isDragging = true;
        AudioSource.PlayOneShot(pickupClip);
        offset = GetMousePosition() - (Vector2)transform.position;
    }

    private void OnMouseUp()
    {
        isDragging = false;
        AudioSource.PlayOneShot(dropClip);
        transform.position = originalPosition;
    }

    private Vector2 GetMousePosition()
    {
        return Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }
}
