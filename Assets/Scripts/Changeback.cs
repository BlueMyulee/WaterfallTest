using UnityEngine;
using UnityEngine.SceneManagement;

public class Changeback : MonoBehaviour
{
    public string oui;
    public void changer()
    {
        SceneManager.LoadScene(oui);
    }
}
