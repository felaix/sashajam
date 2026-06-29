using UnityEngine;
using UnityEngine.EventSystems;

public class PlaySound: MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    [SerializeField] private AudioClip sfxToPlayOnClick;
    [SerializeField] private AudioClip sfxToPlayOnHover;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (sfxToPlayOnClick == null) return;

        SoundManager.Instance.PlaySFX(sfxToPlayOnClick);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (sfxToPlayOnHover == null) return;


        SoundManager.Instance.PlaySFX(sfxToPlayOnHover);
    }

}
