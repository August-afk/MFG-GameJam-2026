using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting;

public class GameManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI sheepCounterText;
    int realSheepCount;
    
    int playerCounter;
    public int PlayerCounter
    {
        get { return playerCounter; }
        set 
        { 
            playerCounter = value;
            playerCounter = (playerCounter < 0) ? 0 : playerCounter;
            sheepCounterText.text = playerCounter.ToString();
        }
    }

    [Preserve]
    void OnMainCounterAdd(InputValue value)
    {
        PlayerCounter += (int)value.Get<float>();
    }
}
