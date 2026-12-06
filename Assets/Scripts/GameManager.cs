using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting;

public class GameManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI sheepCounterText;

    [SerializeField] StageSettings stageSettings;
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

    private void FixedUpdate()
    {
        
    }



    void CheckScore()
    {
        switch(playerCounter - realSheepCount)
        {
            case -8:
                //No sleep
                break;
            case -7:

                break;
            case -6:

                break;
            case -5:

                break;
            case -4:

                break;
            case -3:

                break;
            case -2:

                break;
            case -1:

                break;
            case 0:
                //Yay
                break;
            case 1:

                break;
            case 2:

                break;
            case 3:

                break;
            case 4:

                break;
            case 5:

                break;
            case 6:

                break;
            case 7:

                break;
            case 8:
                //Overslept
                break;
        }
    }
}
