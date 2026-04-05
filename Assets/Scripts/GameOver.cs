using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class GameOver : MonoBehaviour
{
    public GameObject GameOverPainel;

    private void Start()
    {
        GameOverPainel.SetActive(false); 
    }

    public void MostrarGameOver()
    {
        GameOverPainel.SetActive(true);
        Time.timeScale = 0f; 
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
