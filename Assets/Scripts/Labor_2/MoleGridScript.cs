using System;
using UnityEngine;

public class MoleGridScript : MonoBehaviour
{
    private GameObject[] moles;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moles = GameObject.FindGameObjectsWithTag("Mole");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(GameManager.instance.getRemainingTime() <= 0) return;
        if (GameManager.instance.getRemainingTime() > 20)
        {
            foreach(GameObject mole in moles)
            {
                mole.GetComponent<MoleScript>().triggerMoleLift(1);
            }
        }
        else if (GameManager.instance.getRemainingTime() > 10)
        {
            foreach(GameObject mole in moles)
            {
                mole.GetComponent<MoleScript>().triggerMoleLift(2);
            }
        }
        else
        {
            foreach(GameObject mole in moles)
            {
                mole.GetComponent<MoleScript>().triggerMoleLift(3);
            }
        }
    }
}
