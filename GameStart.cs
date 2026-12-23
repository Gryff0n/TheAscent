using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStart : MonoBehaviour
{

    [SerializeField] private AudioSource audioS;
    private Animator anim;
    private PlayerMovement pm;
    private bool init = true;

    private void Start()
    {
        anim = gameObject.GetComponent<Animator>();
        pm = gameObject.GetComponent<PlayerMovement>();
        audioS.enabled = false;
        pm.enabled = false;
        anim.enabled = false;
    }

    private void Update()
    {
        if (Input.GetAxisRaw("Horizontal") != 0 && init)
        {
            init = false;
            StartCoroutine(MayYouFindAQuickEnd());
        }
    }

    IEnumerator MayYouFindAQuickEnd()
    {
        {
            anim.enabled = true;
            // Lance l’animation
            anim.Play("WakeUp");

            // On attend que l’animation se lance
            yield return new WaitForSecondsRealtime(anim.GetCurrentAnimatorStateInfo(0).length+1f);
            pm.enabled = true;
            yield return new WaitForSecondsRealtime(2f);
            audioS.enabled = true;
        }
    }
}
