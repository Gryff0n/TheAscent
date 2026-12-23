using UnityEngine;
using System.Collections;

public class FireflySpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] fireflyPrefabs;
    [SerializeField] private int countMin = 3;
    [SerializeField] private int countMax = 6;
    [SerializeField] private float lifetime = 2f;

    [Header("Launch")]
    [SerializeField] private float launchForceMin = 2f;
    [SerializeField] private float launchForceMax = 5f;
    [SerializeField] private float coneAngleMin = 0f;
    [SerializeField] private float coneAngleMax = 45f;

    [Header("Deceleration")]
    [SerializeField] private float decelerationTime = 0.4f;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeedMin = -90f;
    [SerializeField] private float rotationSpeedMax = 90f;

    [Header("Size")]
    [SerializeField] private float sizeMin = 0.5f;
    [SerializeField] private float sizeMax = 1.5f;

    [Header("Size to Light Ratio")]
    [SerializeField] private float lightRatio = 2f;

    [Header("Animation")]
    [SerializeField] private float animSpeedMin = 0.8f;
    [SerializeField] private float animSpeedMax = 1.5f;

    private PlayerMovement player;

    private void Start()
    {
        player = transform.parent.GetComponent<PlayerMovement>();
    }

    public void SpawnFireflies(Vector2 overrideDir = default)
    {
        int count = Random.Range(countMin, countMax + 1);
        for (int i = 0; i < count; i++)
            StartCoroutine(SpawnOne(overrideDir));
    }

    private IEnumerator SpawnOne(Vector2 overrideDir = default)
    {
        // Direction de base
        Vector2 baseDir;
        float angle = Random.Range(coneAngleMin, coneAngleMax);
        bool facingLeft = player.GetComponent<SpriteRenderer>().flipX;

        if (overrideDir != Vector2.zero)
        {
            // Haut ou bas — le cone s'applique horizontalement autour de la direction
            baseDir = overrideDir;
            float horizontalAngle = Random.Range(-coneAngleMax, coneAngleMax);
            baseDir = Quaternion.Euler(0, 0, horizontalAngle) * baseDir;
        }
        else
        {
            baseDir = facingLeft ? Vector2.left : Vector2.right;
            if (facingLeft) angle = -angle;
            baseDir = Quaternion.Euler(0, 0, angle) * baseDir;
        }

        // Spawn
        GameObject prefab = fireflyPrefabs[Random.Range(0, fireflyPrefabs.Length)];
        GameObject firefly = Instantiate(prefab, transform.position, Quaternion.identity);
        Rigidbody2D rb = firefly.GetComponent<Rigidbody2D>();

        // Taille
        float size = Random.Range(sizeMin, sizeMax);
        firefly.transform.localScale = Vector3.one * size;

        // Lumière
        UnityEngine.Rendering.Universal.Light2D light = firefly.GetComponent<UnityEngine.Rendering.Universal.Light2D>();
        if (light != null)
            light.pointLightOuterRadius = size * lightRatio;

        // Animation
        Animator anim = firefly.GetComponent<Animator>();
        if (anim != null)
            anim.speed = Random.Range(animSpeedMin, animSpeedMax);

        // Lancement
        float rotSpeed = Random.Range(rotationSpeedMin, rotationSpeedMax);
        float force = Random.Range(launchForceMin, launchForceMax);
        rb.velocity = baseDir * force;

        // Décélération
        float t = 0f;
        Vector2 startVel = rb.velocity;
        while (t < decelerationTime)
        {
            t += Time.deltaTime;
            float r = t / decelerationTime;
            rb.velocity = Vector2.Lerp(startVel, Vector2.zero, r * r);
            firefly.transform.Rotate(0, 0, rotSpeed * Time.deltaTime);
            yield return null;
        }
        rb.velocity = Vector2.zero;

        // Rotation sur place
        float remaining = lifetime - decelerationTime;
        float elapsed = 0f;
        while (elapsed < remaining)
        {
            elapsed += Time.deltaTime;
            firefly.transform.Rotate(0, 0, rotSpeed * Time.deltaTime);
            yield return null;
        }

        Destroy(firefly);
    }
}