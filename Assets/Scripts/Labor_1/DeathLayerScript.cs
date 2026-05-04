using UnityEngine;
using TMPro;
using System;

public class DeathLayerScript : MonoBehaviour
{

    public GameObject counterTMP;
    public int counter;


    public BoxCollider boxCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        counterTMP.GetComponent<TextMeshProUGUI>().text = counter.ToString();
    }

    private void OnTriggerEnter(Collider collision)
    {
        if(collision.gameObject.tag == "Ball")
        {
            Destroy(collision.gameObject);
        }
        if(collision.gameObject.tag != "Can") return;
        counter++;
    }




}
