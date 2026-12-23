using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    // Iniciar o nível 1
    public void OnPlayClicked()
    {
        SceneManager.LoadScene("nivel1");
    }

    // Regressar automaticamente ao menu quando perde
    public void OnLose()
    {
        SceneManager.LoadScene("Menu");
    }

    // Sair do jogo
    public void OnQuitClicked()
    {
        Application.Quit();
    }
}
