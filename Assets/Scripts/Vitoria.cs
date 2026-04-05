using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Vitoria : MonoBehaviour
{
    public GameObject vitoria;
    
    private void Start()
    {
        vitoria.SetActive(false);
    }
    public void MostrarVitoria()
    {
        vitoria.SetActive(true);
        Time.timeScale = 0f;
    }
    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
