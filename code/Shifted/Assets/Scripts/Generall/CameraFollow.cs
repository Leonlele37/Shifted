using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    
    private Vector3 offset = new Vector3(0f, 4.5f, -21f);
    private float smoothTime = 0.2f;
    private Vector3 velocity = Vector3.zero;
    [SerializeField] private Transform target;

    void Start()
    {
       
    }

    void Update()
    {
        if (target != null)
        {
            Vector3 targetPosition = target.position + offset;
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
        }
    }
    

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}
