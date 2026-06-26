using UnityEngine;
using System.Collections;

public class Melting : MonoBehaviour
{
    public float meltSpeed = 0.5f;
    public float maxAmplitude = 0.03f;
    public float waveSpeed = 5.0f;
    public float waveFrequency = 5.0f;

    private Material mat;

    void Start()
    {
        Renderer renderer = GetComponent<Renderer>();
        mat = renderer.material;

        //initial
        mat.SetFloat("_MaxAmplitude", 0f);
        mat.SetFloat("_WaveSpeed", waveSpeed);
        mat.SetFloat("_WaveFrequency", waveFrequency);
    }

    
    public void Melt()
    {
        //start the melting animation
        StartCoroutine(MeltAnimation());
    }
    
    //melting animation
    private IEnumerator MeltAnimation()
    {
        //initial size
        Vector3 startScale = transform.localScale;
        float time = 0;

        //melt over time
        while (time < 1)
        {
            time += Time.deltaTime * meltSpeed;
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, time);
            float currentAmplitude = Mathf.SmoothStep(maxAmplitude, 0.003f, time);
            mat.SetFloat("_MaxAmplitude", currentAmplitude);
            yield return null;
        }
        Destroy(gameObject);
        
    }
}
