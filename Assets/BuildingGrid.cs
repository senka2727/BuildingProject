using UnityEngine;
using UnityEngine.Tilemaps;

public class BuildingGrid : MonoBehaviour
{
    public static BuildingGrid Instance;
        
    [SerializeField] private Tilemap BuildingGridComponent;
    [SerializeField] private TileBase[] FreeTile;
    [SerializeField] private TileBase[] OccupiedTile;

    void Start(){
        if(Instance == null) Instance = this;
        else Destroy(this);
    }

    public void SetOccupiedTileStateOnGrid(Vector3Int Coords, bool isOccupied){
        Debug.Log("Paparam");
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

    public Tilemap GetTilemapComponent(){
        return BuildingGridComponent;
    }

    public void ToggleGrid(){
        BuildingGridComponent.gameObject.SetActive(!BuildingGridComponent.gameObject.activeSelf);
    }
}
