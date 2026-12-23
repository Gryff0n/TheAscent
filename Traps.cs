using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Traps : MonoBehaviour
{

    public float knockbackForce = 10f;
    public float knockbackDuration = 0.5f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        Rigidbody2D rb = collision.attachedRigidbody;
        if (rb == null) return;

        Vector2 direction = (collision.transform.position - transform.position).normalized;
        direction = new Vector2(direction.x, direction.y/4f).normalized;
        StartCoroutine(KnockbackCoroutine(collision, rb, direction));
    }

    IEnumerator KnockbackCoroutine(Collider2D collision, Rigidbody2D rb, Vector2 direction)
    {
        PlayerMovement pm = collision.GetComponent<PlayerMovement>();
        if (pm != null) pm.hurt();

        rb.velocity = Vector2.zero;
        rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);

        yield return new WaitForSeconds(knockbackDuration);

        if (pm != null) pm.resume();
    }

}
