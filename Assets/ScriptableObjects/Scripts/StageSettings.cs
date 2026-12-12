using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StageSettings", menuName = "Scriptable Objects/StageSettings")]
public class StageSettings : ScriptableObject
{
    public float stageLength = 60;
    [Header("Include:")]
    public bool Pigs;
    public bool Wolves;
    public bool Troll;
    public bool Ram;

    public float[] speedIncreasesAfterSeconds;
}
public enum AnimalType
    {
        SHEEP,
        PIG,
        WOLF,
        TROLL
    }
