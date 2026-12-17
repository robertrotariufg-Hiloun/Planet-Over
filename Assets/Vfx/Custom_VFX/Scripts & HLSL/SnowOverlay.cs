using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public class SnowOverlay : MonoBehaviour
{
    [SerializeField] private string cameraName = "Main Camera";

    private Camera cam;
    private SpriteRenderer spriteRenderer;

    private void OnEnable()
    {
        cam = GameObject.Find(cameraName).GetComponent<Camera>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void LateUpdate()
    {
        float height = cam.orthographicSize * 2f;
        float width = height * cam.aspect;
        Vector2 spriteSize = spriteRenderer.sprite.bounds.size;

        transform.localScale = new Vector3(width / spriteSize.x, height / spriteSize.y, 1f);
        transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, 0f);
    }
}