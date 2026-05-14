using UnityEngine;

public class PowerUp : MonoBehaviour
{
    private SpriteRenderer sr;
    private Camera cam;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>(); 
        cam = Camera.main;
    }

    private void Update()
    {
        OutCamera();
    }

    private void OutCamera()
    {
        Bounds bounds = sr.bounds;
        Vector3 min = cam.WorldToViewportPoint(bounds.min);
        Vector3 max = cam.WorldToViewportPoint(bounds.max);
        if (min.x < 0 && max.x > 1 && min.y < 0 && max.y > 1)
        {
            Destroy(this.gameObject);
        }
    }
}
