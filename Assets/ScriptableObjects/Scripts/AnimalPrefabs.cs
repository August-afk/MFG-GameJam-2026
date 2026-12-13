using UnityEngine;

[CreateAssetMenu(fileName = "AnimalPrefabs", menuName = "Scriptable Objects/AnimalPrefabs")]
public class AnimalPrefabs : ScriptableObject
{
    public GameObject sheepPrefab;
    public GameObject pigPrefab;
    public GameObject wolvesPrefab;
    public GameObject ramPrefab;

    [Header("TrollPrefabs")]
    public GameObject sheepTroll;
    public GameObject pigTroll;
    public GameObject wolfTroll;
    public GameObject ramTroll;

    [Header("Sounds")]
    public AudioClip[] sheepSounds;
    public AudioClip[] pigSounds;
    public AudioClip[] wolfSounds;
    public AudioClip[] ramSounds;
}
