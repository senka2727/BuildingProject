using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;

public class BuildingCursor : MonoBehaviour
{
    [SerializeField] private Camera PlayerCamera;

    private int SelectedBuildingID;
    [SerializeField] private GameObject[] VisualsBuldings;
    [Space]
    [SerializeField] private GameObject[] BuildingPrefabs;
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

    public void PlaceBuilding(InputAction.CallbackContext context){
        if(gameObject.activeSelf == false) return;

        if(context.phase == InputActionPhase.Canceled){
            if(UIHoverDetector.Instance.isUIHovered()) return;

            Vector2 TargetCoords = GetTargetCoords();

            if(SelectedBuildingID != -1 && VisualsBuldings[SelectedBuildingID].GetComponent<CursorVisualBuilding>().canPlaceMe() == false) return;

            GameObject newBuilding = BuildingGrid.Instance.CreateBuilding(SelectedBuildingID, TargetCoords);

            SaveLoadManager.Instance.AddNewBuilding(SelectedBuildingID, TargetCoords);

            // Vector3Int CellCoord = BuildingGrid.WorldToCell(GetTargetCoords());
            // TileBase Tile = BuildingGrid.GetTile(CellCoord);
        }
    }

    Vector2 GetTargetCoords(){
        return GridManager.Instance.ConvertCoordToGrid(PlayerCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue()));
    }

    void OnDisable(){
        DeselectBuilding();
    }
}
