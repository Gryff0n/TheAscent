using UnityEngine;

public class CameraLook : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Look")]
    [SerializeField] private float lookOffsetY = 3f;
    [SerializeField] private float lookSmoothSpeed = 3f;

    [Header("Fireflies")]
    [SerializeField] private KeyCode fireflyKey = KeyCode.Q;

    private float targetOffsetY = 0f;
    private bool lookingUp;
    private bool lookingDown;

    void Update()
    {
        lookingUp = Input.GetKey(KeyCode.W);
        lookingDown = Input.GetKey(KeyCode.S);

        // Offset caméra
        if (lookingDown) targetOffsetY = -lookOffsetY;
        else if (lookingUp) targetOffsetY = lookOffsetY;
        else targetOffsetY = 0f;

        // Smooth du cameraTarget
        cameraTarget.localPosition = Vector3.Lerp(
            cameraTarget.localPosition,
            new Vector3(0, targetOffsetY, 0),
            Time.deltaTime * lookSmoothSpeed
        );

        if (Input.GetKeyDown(fireflyKey))
        {
            if (lookingDown) playerMovement.SetFireflyDirection(Vector2.down);
            else if (lookingUp) playerMovement.SetFireflyDirection(Vector2.up);
            else playerMovement.SetFireflyDirection(Vector2.zero);
        }
    }
}