using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] private float parallaxFactor = 0.5f; // 0 = fixe, 1 = suit la caméra
    private Transform cam;
    private Vector3 previousCamPosition;

    void Start()
    {
        cam = Camera.main.transform;
        previousCamPosition = cam.position;
    }

    void LateUpdate()
    {
        Vector3 deltaMovement = cam.position - previousCamPosition;
        transform.position += new Vector3(deltaMovement.x * parallaxFactor, deltaMovement.y * parallaxFactor, 0);
        previousCamPosition = cam.position;
    }
}
