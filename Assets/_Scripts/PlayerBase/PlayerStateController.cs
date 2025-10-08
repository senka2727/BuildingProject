using UnityEngine;
using UnityEngine.UI;

public class PlayerStateController : MonoBehaviour
{
    public PlayerState CurrentPlayerState = PlayerState.Idle;

    [SerializeField] private Image IconImage; 
    [SerializeField] private Sprite[] IconsSprites;
    [Space]
    [SerializeField] private GameObject BulidingContent;
    [Space]
    [SerializeField] private GameObject BuildingCursor;
    [SerializeField] private GameObject DeletingCursor;

    public void ChangeStateToIdle(){
        SetPlayerState(PlayerState.Idle);
    }

    public void ChangeStateToBuilding(){
        SetPlayerState(PlayerState.Building);
    }

    public void ChangeStateToDeleting(){
        SetPlayerState(PlayerState.Deleting);
    }



    void SetPlayerState(PlayerState newState){
        CurrentPlayerState = newState;
        
        switch(newState){
            case PlayerState.Idle:
                IconImage.sprite = IconsSprites[0];
                BulidingContent.SetActive(false);

                BuildingCursor.SetActive(false);
                DeletingCursor.SetActive(false);

                BuildingGrid.Instance.SetGridVisibility(false);
                break;
            case PlayerState.Building:
                IconImage.sprite = IconsSprites[1];
                BulidingContent.SetActive(true);

                BuildingCursor.SetActive(true);
                DeletingCursor.SetActive(false);

                BuildingGrid.Instance.SetGridVisibility(true);
                break;
            case PlayerState.Deleting:
                IconImage.sprite = IconsSprites[2];
                BulidingContent.SetActive(false);

                BuildingCursor.SetActive(false);
                DeletingCursor.SetActive(true);

                BuildingGrid.Instance.SetGridVisibility(false);
                break;
        }
    } 
}

public enum PlayerState{
    Idle,
    Building,
    Deleting
}
