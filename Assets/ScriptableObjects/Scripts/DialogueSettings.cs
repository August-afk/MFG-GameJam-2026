using UnityEngine;

[CreateAssetMenu(fileName = "DialogueSettings", menuName = "Scriptable Objects/DialogueSettings")]
public class DialogueSettings : ScriptableObject
{
    public string[] lines;
    public int cutOffLine;
    public int[] duringGameplayTimings;
    [Header("Demo Settings")]
    public int startDemoLine;
    public GameObject[] demoAnimals;
    public float[] demoTimings;
}
