using System;
using UnityEngine;
using UnityEngine.UI;

public class SliderScript : MonoBehaviour
{ 
    
    public Slider slider;
    void Start()
    {
        slider = GetComponent<Slider>();
    }

    public void SetSliderValue(float value)
    {
        slider.value = value/10;
    }
}
