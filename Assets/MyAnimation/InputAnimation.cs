using UnityEngine;

public class InputAnimation : MonoBehaviour
{
    private Animator myani;

    public bool _loop = true;

    public float mytimespeed = 5f;
    void Start()
    {
        myani = this.GetComponent<Animator>();
    }


    void Update()
    {
        if (_loop)
        {
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D))
            {
                myani.Play("Run");
            }
        }
        mytimespeed -= Time.deltaTime;

        if (mytimespeed < 0)
        {
            _loop = true;
            mytimespeed = 5000;
        }
    

        if (Input.GetKeyDown(KeyCode.Space))
        {
            myani.Play("Roll");
            mytimespeed = 5;
            _loop = false;
        }
       
    }
}
