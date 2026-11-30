using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class PlayerCollection : MonoBehaviour

{
    [SerializeField] TextMeshProUGUI terminalText;
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] TextMeshProUGUI hpText;

    float Timer = 100f;
    public int terminalActive = 0;
    private int HP = 30;
    public GameObject portal;

    void Start()
    {
        terminalText.text = "Terminals Opened: " + terminalActive;
        hpText.text = "HEALTH: " + HP.ToString();
        timeText.text = "TIME: " + Timer.ToString();
        portal.SetActive(false);
    }
    public void Update()
    {
        if (terminalActive == 3)
        {
            portal.SetActive(true);
        }
        if (HP == 0)
        {
             SceneManager.LoadSceneAsync(3);
        }
        if (Timer == 0)
        {
             SceneManager.LoadSceneAsync(3);
        }
        terminalText.text = "Terminals Opened: " + terminalActive;
        hpText.text = "HEALTH: " + HP.ToString();
        Timer -= Time.deltaTime;
        timeText.text = Timer.ToString();
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.transform.tag == "Terminal")
        {
            terminalActive++;
        }

        if(other.transform.tag == "Hazard")
        {
            HP--;
        }


        if (other.transform.tag == "Portal")
        {
            SceneManager.LoadSceneAsync(2);
        }
    }

}