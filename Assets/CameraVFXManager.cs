using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using DG.Tweening;

public class CameraVFXManager : MonoBehaviour
{
    public static CameraVFXManager Instance;

    [SerializeField] private bool inBlackoutAnimation;

    [SerializeField] private Image BlackOutImage;
    private Color TransparentColor = new Color(0, 0, 0, 0);

    void Start(){
        if(Instance == null) Instance = this;
        else Destroy(this);
    }

    public void StartBlackoutAnimation(float Duration, float BlackDuration){
        if(inBlackoutAnimation) return;

        inBlackoutAnimation = true;

        StartCoroutine(BlackOutAnimation(Duration, BlackDuration));
    }

    IEnumerator BlackOutAnimation(float Duration, float BlackDuration){
        float FadeDuration = (Duration - BlackDuration) / 2;
        BlackOutImage.DOColor(Color.black, FadeDuration);
        yield return new WaitForSeconds(FadeDuration + BlackDuration);
        BlackOutImage.DOColor(TransparentColor, FadeDuration);
        yield return new WaitForSeconds(FadeDuration);
        inBlackoutAnimation = false;
    }
}
