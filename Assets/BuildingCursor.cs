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

    public void PlaceBuilding(InputAction.CallbackContext context){
        if(gameObject.activeSelf == false) return;

        if(context.phase == InputActionPhase.Canceled){
            if(UIHoverDetector.Instance.isUIHovered()) return;

            Vector2 TargetCoords = GetTargetCoords();

            if(SelectedBuildingID != -1 && VisualsBuldings[SelectedBuildingID].GetComponent<CursorVisualBuilding>().canPlaceMe() == false) return;

            GameObject newBuilding = CreateBuilding(SelectedBuildingID, TargetCoords);

            SaveLoadManager.Instance.AddNewBuilding(SelectedBuildingID, TargetCoords);

            // Vector3Int CellCoord = BuildingGrid.WorldToCell(GetTargetCoords());
            // TileBase Tile = BuildingGrid.GetTile(CellCoord);
        }
    }

    public GameObject CreateBuilding(int newBuildingID, Vector3 newBuildingPos){
        GameObject newBuilding = Instantiate(BuildingPrefabs[newBuildingID], newBuildingPos, Quaternion.identity, BuildingsParent);

        //Меняем сортинг леер чтобы не ломалась изометрия
        int targetSortingOrder = GetNormalizedYCoordOfCell(BuildingGrid.Instance.GetTilemapComponent().WorldToCell(newBuildingPos)) + 1;
        newBuilding.GetComponent<SpriteRenderer>().sortingOrder = targetSortingOrder;

        //Узнаем размеры здания
        Vector2 BuildingTileSize = newBuilding.GetComponent<BoxCollider2D>().size;
        BuildingTileSize = new Vector2(Mathf.Round(BuildingTileSize.x), Mathf.Round(BuildingTileSize.y));

        //Отмечаем занятые тайлы на гриде
        int NormalizedSizeX = (int) (BuildingTileSize.x - 1) / 2;
        int NormalizedSizeY = (int) (BuildingTileSize.y - 1) / 2;
        for(int i = NormalizedSizeX * -1; i < NormalizedSizeX + 1; i++){
            for(int j = NormalizedSizeY * -1; j < NormalizedSizeY + 1; j++){
                BuildingGrid.Instance.SetOccupiedTileStateOnGrid(BuildingGrid.Instance.GetTilemapComponent().WorldToCell(new Vector2(newBuildingPos.x + i, newBuildingPos.y + j)), true);
            }
        }

        return newBuilding;
    }

    Vector2 GetTargetCoords(){
        return GridManager.Instance.ConvertCoordToGrid(PlayerCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue()));
    }

    int GetNormalizedYCoordOfCell(Vector3Int cellPos){
        var b = BuildingGrid.Instance.GetTilemapComponent().cellBounds;
        
        int normalized = cellPos.y - b.yMin;

        normalized = b.size.y - 1 - normalized;

        return normalized;
    }

    void OnDisable(){
        DeselectBuilding();
    }
}
