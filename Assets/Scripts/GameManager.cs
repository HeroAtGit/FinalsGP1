using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI terminalText;
    [SerializeField] TextMeshProUGUI timeText;
    int activeTerminal;
    public GameObject portal;
    void Start()
    {
        terminalText.text = "Terminals Opened: " + activeTerminal;
        portal.SetActive(false);
    }
    void Update()
    {
        if (activeTerminal == 3)
        {
            portal.SetActive(true);
        }
    }

    public void ActivateTerm()
    {
        activeTerminal++;
    }

}
