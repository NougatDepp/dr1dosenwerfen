using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using InputDevice = UnityEngine.XR.InputDevice;

public class XRControllerInput : MonoBehaviour
{
    // XRNode.LeftHand or XRNode.RightHand
    public XRNode controllerNode = XRNode.RightHand;

    public GameObject ballz;

    private InputDevice device;

    void Start()
    {
        TryInitialize();
    }

    void TryInitialize()
    {
        device = InputDevices.GetDeviceAtXRNode(controllerNode);
        if (!device.isValid)
        {
            Debug.LogWarning($"No valid device found for {controllerNode}");
        }
    }

    void Update()
    {
        if (!device.isValid)
        {
            TryInitialize();
            return;
        }

        if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primaryButton, out bool primaryPressed) && primaryPressed)
        {
            Reset();
        }

    }

    public void Reset()
    {
        GameObject[] cans = GameObject.FindGameObjectsWithTag("Can");
                Debug.Log("Ayaya" + cans.Length);

        foreach (GameObject can in cans)
        {
            can.GetComponent<CanScript>().reset();
        }

        GameObject.FindGameObjectWithTag("Death").GetComponent<DeathLayerScript>().counter = 0;

        Instantiate(ballz);
    }

}
