using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;

public class DeletingCursor : MonoBehaviour
{
    [SerializeField] private Camera PlayerCamera;
    [SerializeField] private LayerMask ObstacleLayer;
    [Space]
    [SerializeField] private float DeletingRadius = 0.2f;

    public void DeleteBuilding(InputAction.CallbackContext context){
        if(gameObject.activeSelf == false) return;

        if(context.phase == InputActionPhase.Canceled){
            if(UIHoverDetector.Instance.isUIHovered()) return;

            //Находим нужное здание
            Collider2D TargetBuilding = Physics2D.OverlapCircle(PlayerCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue()), DeletingRadius, ObstacleLayer);

            if(TargetBuilding == null) return; //Если не нашли, выходим
            
            //Узнаем размеры и позицию здания
            Vector2 BuildingCoords = TargetBuilding.transform.position;

            Vector2 BuildingTileSize = TargetBuilding.GetComponent<BoxCollider2D>().size;
            BuildingTileSize = new Vector2(Mathf.Round(BuildingTileSize.x), Mathf.Round(BuildingTileSize.y));

            //Отмечаем клетки на гриде как не занятые
            int NormalizedSizeX = (int) (BuildingTileSize.x - 1) / 2;
            int NormalizedSizeY = (int) (BuildingTileSize.y - 1) / 2;
            for(int i = NormalizedSizeX * -1; i < NormalizedSizeX + 1; i++){
                for(int j = NormalizedSizeY * -1; j < NormalizedSizeY + 1; j++){
                    BuildingGrid.Instance.SetOccupiedTileStateOnGrid(BuildingGrid.Instance.GetTilemapComponent().WorldToCell(new Vector2(BuildingCoords.x + i, BuildingCoords.y + j)), false);
                }
            }

            //Удаляем здание из Сейва
            SaveLoadManager.Instance.DeleteBuildingByCoord(BuildingCoords);

            //Удаляем здание
            Destroy(TargetBuilding.gameObject);
        }
    }
}
