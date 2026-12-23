using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class platform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private Vector3 target;


    private Vector3 worldPointA;
    private Vector3 worldPointB;
    public Vector3 Delta { get; private set; }


    void Start()
    {
        // On convertit les positions locales en world space
        worldPointA = pointA.position;
        worldPointB = pointB.position;
        target = worldPointB;
    }

    void FixedUpdate()
    {
        Vector3 previousPosition = transform.position;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            speed * Time.fixedDeltaTime
        );
        Delta = transform.position - previousPosition;

        if (Vector3.Distance(transform.position, target) < 0.02f)
        {
            target = target == worldPointA ? worldPointB : worldPointA;
        }
    }




}
