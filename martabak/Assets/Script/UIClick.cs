using UnityEngine;

public class UIClick : MonoBehaviour
{
    [SerializeField] private AudioClip clickClip;
    public void PlayClick() { SFXPlayer.Play(clickClip); }
}