using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DarknessBallTimer : MonoBehaviour
{
    [SerializeField] private Transform target;
    public float followSpeed;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            // Calculate the direction from A to B
            Vector3 direction = target.transform.position - transform.position;

            // Normalize the direction to get a unit vector
            direction.Normalize();

            // Move A towards B by a certain amount each frame
            transform.Translate(direction * (followSpeed * Time.deltaTime));
        }
    }
    }

