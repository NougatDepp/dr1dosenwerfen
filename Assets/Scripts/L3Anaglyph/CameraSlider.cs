using System;
using UnityEngine;

public class CameraSlider : MonoBehaviour
{
    [SerializeField]
    private GameObject cL, cR;

    [SerializeField] [Range(0.058f, 0.071f)]
    private float IPD = 0.063f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cL.transform.localPosition = new Vector3(-IPD / 2, 0, 0);
        cR.transform.localPosition = new Vector3(IPD / 2, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        cL.transform.localPosition = new Vector3(-IPD / 2, 0, 0);
        cR.transform.localPosition = new Vector3(IPD / 2, 0, 0);
    }
}
