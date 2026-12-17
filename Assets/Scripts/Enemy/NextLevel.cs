using UnityEngine;
using UnityEngine.SceneManagement;
public class NextLevel : MonoBehaviour
{
    public string loadSceneTo;
    private void OnTriggerEnter(Collider other)
    {
        SceneManager.LoadScene(loadSceneTo);
    }

}
