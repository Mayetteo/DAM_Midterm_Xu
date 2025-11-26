using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int puntiSx = 0;
    public int puntiDx = 0;

    public UIManager uiManager;

    public void ExitSx()
    {
        puntiDx++;
        uiManager.UpdateDx();
    }

    public void ExitDx()
    {
        puntiSx++;
        uiManager.UpdateSx();
    }

    

}
