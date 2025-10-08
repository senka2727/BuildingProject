using UnityEngine;
using UnityEngine.Tilemaps;

public class BuildingGrid : MonoBehaviour
{
    public static BuildingGrid Instance;
        
    [SerializeField] private Tilemap BuildingGridComponent;
    [SerializeField] private TileBase[] FreeTile;
    [SerializeField] private TileBase[] OccupiedTile;
    [Space]
    [SerializeField] private GameObject[] BuildingPrefabs;

    void Start(){
        if(Instance == null) Instance = this;
        else Destroy(this);
    }

    public void SetOccupiedTileStateOnGrid(Vector3Int Coords, bool isOccupied){
        if(BuildingGridComponent.HasTile(Coords) == false) return;

        if(isOccupied){
            if(Coords.x % 2 == 0 && Coords.y % 2 == 0){
                BuildingGridComponent.SetTile(Coords, OccupiedTile[0]);
            } else{
                BuildingGridComponent.SetTile(Coords, OccupiedTile[1]);
            }
        } else{
            if(Coords.x % 2 == 0 && Coords.y % 2 == 0){
                BuildingGridComponent.SetTile(Coords, FreeTile[0]);
            } else{
                BuildingGridComponent.SetTile(Coords, FreeTile[1]);
            }
        }
    }

    public GameObject CreateBuilding(int newBuildingID, Vector3 newBuildingPos){
        GameObject newBuilding = Instantiate(BuildingPrefabs[newBuildingID], newBuildingPos, Quaternion.identity);

        //Меняем сортинг леер чтобы не ломалась изометрия
        int targetSortingOrder = GetNormalizedYCoordOfCell(BuildingGridComponent.WorldToCell(newBuildingPos)) + 1;
        newBuilding.GetComponent<SpriteRenderer>().sortingOrder = targetSortingOrder;

        //Узнаем размеры здания
        Vector2 BuildingTileSize = newBuilding.GetComponent<BoxCollider2D>().size;
        BuildingTileSize = new Vector2(Mathf.Round(BuildingTileSize.x), Mathf.Round(BuildingTileSize.y));

        //Отмечаем занятые тайлы на гриде
        int NormalizedSizeX = (int) (BuildingTileSize.x - 1) / 2;
        int NormalizedSizeY = (int) (BuildingTileSize.y - 1) / 2;
        for(int i = NormalizedSizeX * -1; i < NormalizedSizeX + 1; i++){
            for(int j = NormalizedSizeY * -1; j < NormalizedSizeY + 1; j++){
                SetOccupiedTileStateOnGrid(BuildingGridComponent.WorldToCell(new Vector2(newBuildingPos.x + i, newBuildingPos.y + j)), true);
            }
        }

        return newBuilding;
    }

    int GetNormalizedYCoordOfCell(Vector3Int cellPos){
        var b = BuildingGridComponent.cellBounds;
        
        int normalized = cellPos.y - b.yMin;

        normalized = b.size.y - 1 - normalized;

        return normalized;
    }

    public Tilemap GetTilemapComponent(){
        return BuildingGridComponent;
    }

    public void SetGridVisibility(bool isVisible){
        BuildingGridComponent.gameObject.SetActive(isVisible);
    }
}
