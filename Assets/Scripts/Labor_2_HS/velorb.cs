using System;
using UnityEngine;

public class velorb : MonoBehaviour
{
    private Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(rb.linearVelocity.magnitude);
    }
}
