using UnityEngine;
using System.Collections;



public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target; // ton joueur
    [SerializeField] private Transform minTrans; 
    [SerializeField] private Transform maxTrans; 

    // Limites du niveau
    private Vector2 minBounds;
    private Vector2 maxBounds;
    private Camera cam;
    private float screenWidth, screenHeight, heightPad, widthPad;

    private void Start()
    {
        minBounds = minTrans.position;
        maxBounds = maxTrans.position;
        cam = Camera.main;
        screenHeight = cam.orthographicSize*2;
        screenWidth = screenHeight*cam.aspect;
        heightPad = screenHeight / 2;
        widthPad = screenWidth / 2;

    }


    void LateUpdate()
    {
        Vector3 desiredPosition = target.position;


        // Clamping pour ne jamais sortir des limites
        desiredPosition.x = Mathf.Clamp(desiredPosition.x, minBounds.x+widthPad, maxBounds.x-widthPad);
        desiredPosition.y = Mathf.Clamp(desiredPosition.y, minBounds.y+heightPad, maxBounds.y-heightPad);

        transform.position = new Vector3(desiredPosition.x, desiredPosition.y, transform.position.z);
    }


    public IEnumerator Shake(float duration, float magnitude)
    {
        Vector3 originalPos = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = originalPos + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPos;
    }

}


