using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    public float r_value = 1.0f;
    public float g_value = 1.0f;
    public float b_value = 1.0f;
    void Start()
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            Color c = renderer.material.color;
            c.r *= r_value;
            c.g *= g_value;
            c.b *= b_value;
            renderer.material.color = c;
        }
    }
}
