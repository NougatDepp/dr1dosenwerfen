using UnityEngine;

public class CanScript : MonoBehaviour
{

    private Vector3 myPosition;
    private Quaternion myRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myPosition = gameObject.transform.position;
        myRotation = gameObject.transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    public void reset()
    {

        gameObject.transform.position = myPosition;
        gameObject.transform.rotation = myRotation;

    }
}
