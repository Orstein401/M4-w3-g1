
using UnityEngine;
using UnityEngine.SceneManagement;

public class ManagerMenu : MonoBehaviour
{
    [SerializeField] private GameObject option;
    [SerializeField] private GameObject mainMenu;


    public void OnPlay()
    {
        SceneManager.LoadScene("Scene1");
    }

    public void Option()
    {
        option.SetActive(true);
        mainMenu.SetActive(false);
        
    }
    public void Return()
    {
        option.SetActive(false);
        mainMenu.SetActive(true);

    }
    public void SaveOption()
    {
        Debug.Log("Ho salvato");
    }

    public void Credits()
    {
        SceneManager.LoadScene("Scene2");
    }
}
