using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting;

public class GameManager : MonoBehaviour
{
    [SerializeField] int playerCounter;
    int realSheepCounter;

    [Preserve]
    void OnMainCounterAdd(InputValue value)
    {
        playerCounter += (int)value.Get<float>();
    }
}
