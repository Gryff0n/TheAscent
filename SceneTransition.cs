using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneTransition : MonoBehaviour
{
    private bool triggered = false;
    [SerializeField] private SceneFader sceneFader;
    [SerializeField] private string sceneName;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (other.CompareTag("Player"))
        {
            triggered = true;
            sceneFader.FadeToScene(sceneName);

        }
    }
}
