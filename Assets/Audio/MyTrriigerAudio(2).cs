using UnityEngine;

public class MyTrriigerAudio : MonoBehaviour
{
    private AudioSource[] myAudioGame;

    public bool loop = false;

  

    private void Start()
    {
        myAudioGame = this.GetComponents<AudioSource>();
    }


    private void Update()
    {
        if (Input.GetKey(KeyCode.E))
        {
            if (loop)
            {
                myAudioGame[0].Play();

                loop = false;
            }
      
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "a")
        {

            loop = true;

        }
        else if (other.gameObject.tag == "Damage")
        {
            myAudioGame[1].Play();
        }
    }
    private void OnTriggerExit(Collider other)
    {

        if (other.gameObject.tag == "a")
        {

            loop = false;

        }
    }
    public void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            myAudioGame[2].Play();
        }
    }
}
