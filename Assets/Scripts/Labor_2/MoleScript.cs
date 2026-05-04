using UnityEngine;
using UnityEngine.UIElements;

public class MoleScript : MonoBehaviour
{

private Animator _anim;
    private bool lifted = false;

    void Start()
    {
        _anim = gameObject.GetComponent<Animator>();
    }
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Hammer")
        {
            CancelInvoke();
            GameManager.instance.increaseScore();
            lifted = false;
            _anim.SetTrigger("Hit");
        }
    }

    public void triggerMoleLift(int prob)
    {
        if(lifted) return;
        if(UnityEngine.Random.Range(0,500) < prob)
        {
            _anim.SetTrigger("Rise");
            Invoke("miss", UnityEngine.Random.Range(3,5));
        }

    }

    public void setLifted()
    {
        lifted = true;
    }

    public void miss()
    {
        lifted = false;
        _anim.SetTrigger("Hit");
    }
}
