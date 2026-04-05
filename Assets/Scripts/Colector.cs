using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Colector : MonoBehaviour
{
    public GameManeiger gameManager;
    
    
    private void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            case "Collectible":
                gameManager.AddPoints(1);
                Destroy(other.gameObject);
                break;

            case "Ouro":
                gameManager.AddPoints(2);
                Destroy(other.gameObject);
                break;

            case "Diamante":
                gameManager.AddPoints(3);
                Destroy(other.gameObject);
                break;

            case "Morte":
                Debug.Log("GameOver");
                FindAnyObjectByType<GameOver>().MostrarGameOver();
                gameObject.SetActive(false);
                break;
        }
        
    }
    
}