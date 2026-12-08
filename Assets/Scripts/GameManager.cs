using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting;
using System.Collections.Generic;
using System.Linq;

public class GameManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI sheepCounterText;
    [SerializeField] StageSettings stageSettings;
    [SerializeField] AnimalPrefabs animalPrefabs;
    int realSheepCount;

    float timeUntilNextSpawn;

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
        if(timeUntilNextSpawn < 0)
        {
            realSheepCount += SpawnAnimal();
        }
        else
        {
            timeUntilNextSpawn -= Time.fixedDeltaTime;
        }
    }

    int SpawnAnimal()
    {
        timeUntilNextSpawn = Random.Range(1, 5);
        // random number between zero and total probability
        int rand = Random.Range(1, 5);
        // check if animal is true
        if (stageSettings.Pigs)
        {
            if(rand <= 1)
            {
                Instantiate(animalPrefabs.pigPrefab);
                return 0;
            }
            else
            {
                rand -= 1;
            }
        }
        if (stageSettings.Wolves)
        {
            if (rand <= 1)
            {
                //Spawn Wolf
                return -2;
            }
            else
            {
                rand -= 1;
            }
        }
        if (stageSettings.Troll)
        {
            if (rand <= 1)
            {
                //Spawn Troll
                return 0;
            }
            else
            {
                rand -= 1;
            }
        }
        Instantiate(animalPrefabs.sheepPrefab);
        return 1;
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
