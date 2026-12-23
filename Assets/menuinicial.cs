
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void OnPlayClicked()
    {
        SceneManager.LoadScene("nivel1");
    }
}
