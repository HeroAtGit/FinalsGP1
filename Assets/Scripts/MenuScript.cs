using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
    
{
    public GameObject panel;

    void Awake()
    {
        panel.SetActive(false);
    }
    public void A_Play()
    {
        SceneManager.LoadSceneAsync(1);
    }
    public void A_Main()
    {
        SceneManager.LoadSceneAsync(0);
    }

     public void A_Quit()
    {
        Application.Quit();
    }

    public void A_HowtoOpen()
    {
        panel.SetActive(true);
    }
    
    public void A_HowtoClose()
    {
        panel.SetActive(false);
    }
}