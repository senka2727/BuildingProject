using System.IO;
using System.Collections.Generic;
using UnityEngine;

public class SaveLoadManager : MonoBehaviour
{
    public static SaveLoadManager Instance;

    [SerializeField] private List<BuildingData> PlayerBuildings;
    [Space]
    [SerializeField][Tooltip("Сохранять игру автоматически каждую n секунд, если n секунд равно 0 то автосохранения не будет")] private float AutosaveEverySeconds = 0f;
    [Space]
    [SerializeField] private BuildingCursor BuildingCursor;
    [Space]
    [SerializeField] private bool saveGameEveryBuildingChange = true;

    private string SavePath;

    void Start(){
        if(Instance == null) Instance = this;
        else Destroy(this);

        SavePath = Application.dataPath + "/Save.json";
        Debug.Log(SavePath);

        LoadGame();

        if(AutosaveEverySeconds > 0) InvokeRepeating("SaveGame", AutosaveEverySeconds, AutosaveEverySeconds);
    }

    public void AddNewBuilding(int newBuildingID, Vector2 newBuildingPos){
        BuildingData newData = new BuildingData();

        newData.BuildingID = newBuildingID;
        newData.Position = newBuildingPos;

        PlayerBuildings.Add(newData);

        if(saveGameEveryBuildingChange) SaveGame();
    }  

    public void DeleteBuildingByCoord(Vector2 TargetCoord){
        BuildingData FoundBuilding = PlayerBuildings.Find(building => building.Position == TargetCoord);

        if(FoundBuilding != null) PlayerBuildings.Remove(FoundBuilding);

        if(saveGameEveryBuildingChange) SaveGame();
    }

    public void SaveGame(){
        BulidingDataListWrapper wrapper = new BulidingDataListWrapper { list = PlayerBuildings };

        string json = JsonUtility.ToJson(wrapper, true);
        File.WriteAllText(SavePath, json);
    }

    public void LoadGame(){
        if(!File.Exists(SavePath)){
            Debug.LogError("Файл не найден: " + SavePath);
            return;
        }

        //Читаем в стринг
        string json = File.ReadAllText(SavePath);

        //Записываем
        BulidingDataListWrapper wrapper = JsonUtility.FromJson<BulidingDataListWrapper>(json);

        // Возврат списка (если файл пустой - новый список)
        PlayerBuildings = wrapper?.list ?? new List<BuildingData>();

        //Создаем здания
        foreach(var Building in PlayerBuildings){
            BuildingCursor.CreateBuilding(Building.BuildingID, Building.Position);
        }
    }

    public void DeleteSavedGame(){
        if(File.Exists(SavePath)){
            File.Delete(SavePath);
            Debug.Log("Файл удалён: " + SavePath);
        } else{
           Debug.LogError("Файл не найден: " + SavePath);
        }
    }
}

[System.Serializable]
public class BuildingData{
    public int BuildingID;
    public Vector2 Position;
}

[System.Serializable] //Нужно для простой реализации сохранения, если бы это был реальный проект я бы использовал внешний плагин от Newtonsoft и 
public class BulidingDataListWrapper{ // записывал бы лист напрямую
    public List<BuildingData> list = new List<BuildingData>();
}