using UnityEngine;

public class AudioHandler : MonoBehaviour
{
    [SerializeField] AudioClip[] insertStepSounds;
    static AudioClip[] stepSounds;
    static AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        stepSounds = insertStepSounds;
    }

    public static void GetStepSound()
    {
        audioSource.PlayOneShot(stepSounds[(int)Mathf.Floor(Random.Range(0, stepSounds.Length))]);
    }
}
