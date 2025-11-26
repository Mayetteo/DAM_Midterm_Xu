using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI puntiSx;
    public TextMeshProUGUI puntiDx;

    public GameManager gameManager; 

    void Awake()
    {
        puntiSx.text = "0";
        puntiDx.text = "0";
    }

    public void UpdateDx()
    {
        puntiDx.text = gameManager.puntiDx.ToString();
    }

    public void UpdateSx()
    {
        puntiSx.text = gameManager.puntiSx.ToString();
    }

}
