
using UnityEngine;
using UnityEngine.SceneManagement;

public class controlador : MonoBehaviour
{
    // Reiniciar o nível 1
    public void reiniciar()
    {
        SceneManager.LoadScene("nivel1");
    }

    // Avançar para o nível 2
    public void mudar()
    {
        SceneManager.LoadScene("nivel2");
    }
}
