using UnityEngine;
using TMPro;
using UnityEngine.UI;
using JetBrains.Annotations;
using Unity.VisualScripting;

public class GameManeiger : MonoBehaviour
{
    public Vitoria vitoria;
    
    public int score = 0;

    public void AddPoints(int value)
    {
        score += value;
        Debug.Log("Pontuação: " +score);
        VerificarVitoria();

    }
    public int pontuacaoParaVencer = 8; 

    

    

    private void VerificarVitoria()
    {
        if (score >= pontuacaoParaVencer)
        {
            Debug.Log("Vitoria!");
            vitoria.MostrarVitoria();
        }
    }
}
