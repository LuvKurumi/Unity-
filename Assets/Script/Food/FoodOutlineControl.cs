using UnityEngine;

public class OutlineController : MonoBehaviour
{
    [Header("Outline Settings")]
    [SerializeField] private bool showOutlineOnStart = false;
    [SerializeField] private float interactionDistance = 3f;
    [SerializeField] private Color outlineColor = new Color(1f, 0.8f, 0f, 1f);
    [SerializeField] private float outlineWidth = 0.03f;
    [SerializeField] private float outlineIntensity = 1.5f;
    
    [Header("Animation Settings")]
    [SerializeField] private bool enablePulseAnimation = true;
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseMin = 0.8f;
    [SerializeField] private float pulseMax = 1.5f;
    
    private Material outlineMaterial;
    private bool isOutlineVisible = false;
    private float currentPulseValue = 1f;
    private Transform playerTransform;
    
    private int outlineColorID;
    private int outlineWidthID;
    private int outlineIntensityID;

    void Start()
    {
        InitializeOutline();
        FindPlayer();
    }

    void Update()
    {
        if (enablePulseAnimation && isOutlineVisible)
        {
            UpdatePulseAnimation();
        }
        
        CheckPlayerDistance();
    }

    private void InitializeOutline()
    {
        Renderer renderer = GetComponent<Renderer>();

        outlineMaterial = renderer.material;

        outlineColorID = Shader.PropertyToID("_OutlineColor");
        outlineWidthID = Shader.PropertyToID("_OutlineWidth");
        outlineIntensityID = Shader.PropertyToID("_OutlineIntensity");

        SetOutlineProperties(outlineColor, outlineWidth, outlineIntensity);
        
        SetOutlineVisible(showOutlineOnStart);
    }

    private void FindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }
    private void CheckPlayerDistance()
    {
        if (playerTransform == null) return;

        float distance = Vector3.Distance(transform.position, playerTransform.position);
        
        if (distance <= interactionDistance)
        {
            if (!isOutlineVisible)
            {
                SetOutlineVisible(true);
            }
        }
        else
        {
            if (isOutlineVisible && !showOutlineOnStart)
            {
                SetOutlineVisible(false);
            }
        }
    }

    private void SetOutlineProperties(Color color, float width, float intensity)
    {
        if (outlineMaterial == null) return;

        outlineMaterial.SetColor(outlineColorID, color);
        outlineMaterial.SetFloat(outlineWidthID, width);
        outlineMaterial.SetFloat(outlineIntensityID, intensity);
    }

    public void SetOutlineVisible(bool visible)
    {
        if (outlineMaterial == null) return;

        isOutlineVisible = visible;
        
        if (visible)
        {
            SetOutlineProperties(outlineColor, outlineWidth, outlineIntensity);
        }
        else
        {
            SetOutlineProperties(outlineColor, 0f, 0f);
        }
    }


    private void UpdatePulseAnimation()
    {
        currentPulseValue = Mathf.Lerp(pulseMin, pulseMax, 
            (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);
        
        outlineMaterial.SetFloat(outlineIntensityID, outlineIntensity * currentPulseValue);
    }

    public void SetOutlineColor(Color color)
    {
        outlineColor = color;
        if (isOutlineVisible)
        {
            SetOutlineProperties(outlineColor, outlineWidth, outlineIntensity * currentPulseValue);
        }
    }

    public void SetOutlineWidth(float width)
    {
        outlineWidth = width;
        if (isOutlineVisible)
        {
            SetOutlineProperties(outlineColor, outlineWidth, outlineIntensity * currentPulseValue);
        }
    }

    public void SetInteractionDistance(float distance)
    {
        interactionDistance = distance;
    }

    public void ShowOutlineTemporary(float duration = 1f)
    {
        SetOutlineVisible(true);
        Invoke(nameof(HideOutlineAfterDelay), duration);
    }

    private void HideOutlineAfterDelay()
    {
        if (!showOutlineOnStart)
        {
            SetOutlineVisible(false);
        }
    }

    void OnDestroy()
    {
        if (outlineMaterial != null && outlineMaterial.name.Contains("(Instance)"))
        {
            DestroyImmediate(outlineMaterial);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}