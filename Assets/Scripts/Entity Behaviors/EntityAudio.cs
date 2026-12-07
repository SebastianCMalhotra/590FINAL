using UnityEngine;

public class EnemyAudio : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] private AudioSource audioSource;

    [Header("Spawn Sounds")]
    [SerializeField] private AudioClip[] spawnSounds;

    [Header("Jumpscare Sounds")]
    [SerializeField] private AudioClip[] jumpscareSounds;

    public void PlaySpawnSound()
    {
        PlayRandom(spawnSounds);
    }

    public void PlayJumpscareSound()
    {
        PlayRandom(jumpscareSounds);
    }

    private void PlayRandom(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0)
            return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        audioSource.PlayOneShot(clip);
    }
}