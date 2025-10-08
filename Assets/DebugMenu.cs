using UnityEngine;

public class DebugMenu : MonoBehaviour
{
    public void SaveGame(){
        SaveLoadManager.Instance.SaveGame();
    }

    public void LoadGame(){
        SaveLoadManager.Instance.LoadGame();
    }

    public void DeleteSave(){
        SaveLoadManager.Instance.DeleteSavedGame();
    }
}
