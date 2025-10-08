using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    private Vector3 CameraStartPos;
    [SerializeField] private float MaxDistanceFromStartPos = 100f;

    private Vector3 Origin;
    private Vector3 Difference;

    private Camera PlayerCamera;

    private bool isDragging;
    [SerializeField] private bool canDrag = true;

    void Awake(){
        PlayerCamera = GetComponent<Camera>();
        CameraStartPos = transform.position;
    }

    public void OnDrag(InputAction.CallbackContext ctx){
        if(ctx.started) Origin = GetMousePosition();
        isDragging = ctx.started || ctx.performed;
    }

    void LateUpdate(){
        if(!isDragging || !canDrag) return;

        Difference = GetMousePosition() - transform.position;
        transform.position = Origin - Difference;

        if(Mathf.Abs(transform.position.x - CameraStartPos.x) > MaxDistanceFromStartPos || Mathf.Abs(transform.position.y - CameraStartPos.y) > MaxDistanceFromStartPos){
            canDrag = false;

            StartCoroutine(ResetCanDragWithDelay(2f));
            StartCoroutine(ResetCamPosWithDelay(0.6f));
            CameraVFXManager.Instance.StartBlackoutAnimation(2f, 0.5f);
        }
    }

    IEnumerator ResetCanDragWithDelay(float Seconds){    
        yield return new WaitForSeconds(Seconds);
        canDrag = true;
    }

    IEnumerator ResetCamPosWithDelay(float Seconds){
        yield return new WaitForSeconds(Seconds);
        transform.position = CameraStartPos;
    }

    Vector3 GetMousePosition(){
        return PlayerCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
    }
}
