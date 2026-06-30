using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class UIButtonEvent : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        VisualElement root  = GetComponent<UIDocument>().rootVisualElement;
        Button dosenwerfen = root.Q<Button>("Dosen");
        Button whackAMole = root.Q<Button>("Whack");
        Button highstrike = root.Q<Button>("High");
        Button anaglyph = root.Q<Button>("Anaglyph");
        Button gaussian = root.Q<Button>("Gaussian");


        dosenwerfen.clicked += () => SceneManager.LoadScene("DR_Dosenwerfen");
        whackAMole.clicked += () => SceneManager.LoadScene("L2_Whack A Mole");
        highstrike.clicked += () => SceneManager.LoadScene("L2_High Striker");
        anaglyph.clicked += () => SceneManager.LoadScene("3D Anaglyph");

    }

}
