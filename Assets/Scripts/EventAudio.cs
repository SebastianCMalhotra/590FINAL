using UnityEngine;

public class EventAudio : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] private AudioSource audioSource;

    [Header("Sound List")]
    [SerializeField] private AudioClip entityDeathEnding;
    // add more as needed

    public void PlayEntityDeathEnding()
    {
        AudioClip clip = entityDeathEnding;
        audioSource.PlayOneShot(clip);
    }


}
