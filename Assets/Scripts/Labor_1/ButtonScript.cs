using System;
using UnityEngine;

public class ButtonScript : MonoBehaviour
{
    

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Button pressed");
        if (other.gameObject.tag == "ButtonBase")
        {
            Reset();
        }
    }
    
    private void Reset()
    {
        GameObject[] cans = GameObject.FindGameObjectsWithTag("Can");
        GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball");

        foreach (GameObject can in cans)
        {
            can.GetComponent<CanScript>().reset();
        }

        foreach (GameObject ball in balls)
        {
            ball.GetComponent<CanScript>().reset();
        }

        GameObject.FindGameObjectWithTag("Death").GetComponent<DeathLayerScript>().counter = 0;

    }
}
