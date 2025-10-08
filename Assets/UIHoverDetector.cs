using UnityEngine;
using UnityEngine.EventSystems;

public class UIHoverDetector : MonoBehaviour
{
    public static UIHoverDetector Instance;

    void Start(){
        if(Instance == null) Instance = this;
        else Destroy(this);
    }

    public bool isUIHovered(){
        return EventSystem.current.IsPointerOverGameObject();
    }
}
