using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    [SerializeField] private float GridFactor;

    void Start(){
        if(Instance == null) Instance = this;
        else Destroy(this);
    }

    // public void SpawnBlock(GameObject BlockPrefab, Vector2 RawCoords){
    //     Instantiate(BlockPrefab, ConvertCoordToGrid(RawCoords), Quaternion.identity, BlocksParent);
    // }

    public Vector2 ConvertCoordToGrid(Vector2 coord){
        float x = Mathf.Round(coord.x / GridFactor);
        float y = Mathf.Round(coord.y / GridFactor);

        return new Vector2(x, y);
    }
}
