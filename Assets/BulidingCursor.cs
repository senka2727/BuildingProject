using UnityEngine;
using UnityEngine.InputSystem;

public class BulidingCursor : MonoBehaviour
{
    [SerializeField] private Camera PlayerCamera;

    private int SelectedBuildingID;
    [SerializeField] private GameObject[] VisualsBuldings;
    [Space]
    [SerializeField] private GameObject[] BuildingPrefabs;
    [SerializeField] private Transform BuildingsParent;
    [Space]
    [SerializeField] private LayerMask ObstacleLayer;

    void Update(){
        transform.position = GetTargetCoords();
    }

    public void SelectBuilding(int BuildingID){
        if(BuildingID == SelectedBuildingID){
            DeselectBuilding();
            return;
        }

        HideBuildings();

        SelectedBuildingID = BuildingID;

        VisualsBuldings[SelectedBuildingID].SetActive(true);
    }

    public void DeselectBuilding(){
        HideBuildings();
        SelectedBuildingID = -1;
    }

    void HideBuildings(){
        foreach(GameObject Building in VisualsBuldings){
            Building.SetActive(false);
        }
    }

    public void PlaceBuilding(){
        if(SelectedBuildingID != -1 && VisualsBuldings[SelectedBuildingID].GetComponent<CursorVisualBuilding>().canPlaceMe() == false) return;

        Instantiate(BuildingPrefabs[SelectedBuildingID], GetTargetCoords(), Quaternion.identity);
    }

    Vector2 GetTargetCoords(){
        return GridManager.Instance.ConvertCoordToGrid(PlayerCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue()));
    }

    // bool canPlaceBuilding(){
    //     if(SelectedBuildingID == -1) return false; //If nothing selected
    //     if(Physics2D.OverlapBox(VisualsBuldings[SelectedBuildingID].transform.position, VisualsBuldings[SelectedBuildingID].transform.localScale, ObstacleLayer) != null) return false;

    //     return true;
    // }
}
