using UnityEngine;

public class TerminalSystem : MonoBehaviour
{

    private BoxCollider terminalCollider;
    private Renderer objRenderer;
    public Color activeColor = new Color(0.1f, 1f, 0.3f);

    void Start()
    {
        objRenderer = GetComponent<Renderer>();
        terminalCollider = GetComponent<BoxCollider>();
        terminalCollider.enabled = true;
    }

    public void OnTriggerEnter(Collider activate)
    {
        if(activate.CompareTag("Player"))
        {
            terminalCollider.enabled = false;
            objRenderer.material.color = Color.green;
        }
    }

}
