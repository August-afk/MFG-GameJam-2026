using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI sheepCounterText;
    [SerializeField] GameObject levelFinishedUI;
    [SerializeField] StageSettings stageSettings;
    [SerializeField] AnimalPrefabs animalPrefabs;
    int realSheepCount;

    float timeUntilNextSpawn;
    float maxSpawnInterval = 5;

    float levelTime;
    public LevelStage levelStageEnum = LevelStage.START;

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

    private void Start()
    {
        levelTime = stageSettings.stageLength;
    }

    [Preserve]
    void OnMainCounterAdd(InputValue value)
    {
        PlayerCounter += (int)value.Get<float>();
    }

    public void StartGame()
    {
        PlayerCounter = 0;
        realSheepCount = 0;
        levelStageEnum = LevelStage.GAMEPLAY;
        StartCoroutine(IncreaseSpeedOverTime());
    }

    private void FixedUpdate()
    {
        if(levelStageEnum == LevelStage.GAMEPLAY)
        {
            if (timeUntilNextSpawn < 0)
            {
                realSheepCount += SpawnAnimal();
            }
            else
            {
                timeUntilNextSpawn -= Time.fixedDeltaTime;
            }
            levelTime -= Time.fixedDeltaTime;
            if (levelTime <= 0)
            {
                levelStageEnum = LevelStage.END;
                StartCoroutine(FinishLevel());
            }
        }
    }

    IEnumerator IncreaseSpeedOverTime()
    {
        for(int i = 0; i < stageSettings.speedIncreasesAfterSeconds.Length; i++)
        {
            yield return new WaitForSeconds(stageSettings.speedIncreasesAfterSeconds[i]);
            maxSpawnInterval -= 0.5f;
        }
    }

    int SpawnAnimal()
    {
        timeUntilNextSpawn = Random.Range(0.2f, maxSpawnInterval);
        // random number between zero and total probability
        int rand = Random.Range(1, 6);
        int trollChance = (stageSettings.Troll) ? Random.Range(1, 6) : 0;
        // check if animal is true
        if (stageSettings.Pigs)
        {
            if(rand <= 1)
            {
                if(trollChance == 1)
                {
                    Instantiate(animalPrefabs.pigTroll);
                    return 0;
                }
                else
                {
                    Instantiate(animalPrefabs.pigPrefab);
                    return 0;
                }
            }
            else
            {
                rand -= 1;
            }
        }
        if (stageSettings.Wolves && realSheepCount >= 2)
        {
            if (rand <= 1)
            {
                if (trollChance == 1)
                {
                    Instantiate(animalPrefabs.wolfTroll);
                    return 0;
                }
                else
                {
                    Instantiate(animalPrefabs.wolvesPrefab);
                    return -2;
                }
            }
            else
            {
                rand -= 1;
            }
        }
        if (stageSettings.Ram)
        {
            if (rand <= 1)
            {
                timeUntilNextSpawn += 2;
                if (trollChance == 1)
                {
                    Instantiate(animalPrefabs.ramTroll);
                    return 0;
                }
                else
                {
                    Instantiate(animalPrefabs.ramPrefab);
                    return 5;
                }
            }
            else
            {
                rand -= 1;
            }
        }
        if (trollChance == 1)
        {
            Instantiate(animalPrefabs.sheepTroll);
            return 0;
        }
        else
        {
            Instantiate(animalPrefabs.sheepPrefab);
            return 1;
        }
    }

    public void SpawnSpecificAnimal(GameObject animal)
    { 
        if(animal == animalPrefabs.sheepPrefab)
        {
            Instantiate(animalPrefabs.sheepPrefab);
            realSheepCount += 1;
            return;
        }
        if (animal == animalPrefabs.sheepTroll)
        {
            Instantiate(animalPrefabs.sheepTroll);
            realSheepCount += 0;
            return;
        }
        if (animal == animalPrefabs.pigPrefab)
        {
            Instantiate(animalPrefabs.pigPrefab);
            realSheepCount += 0;
            return;
        }
        if (animal == animalPrefabs.pigTroll)
        {
            Instantiate(animalPrefabs.pigTroll);
            realSheepCount += 0;
            return;
        }
        if (animal == animalPrefabs.wolvesPrefab)
        {
            Instantiate(animalPrefabs.wolvesPrefab);
            realSheepCount += -2;
            return;
        }
        if (animal == animalPrefabs.wolfTroll)
        {
            Instantiate(animalPrefabs.wolfTroll);
            realSheepCount += 0;
            return;
        }
        if (animal == animalPrefabs.ramPrefab)
        {
            Instantiate(animalPrefabs.ramPrefab);
            realSheepCount += 5;
            return;
        }
        if (animal == animalPrefabs.ramTroll)
        {
            Instantiate(animalPrefabs.ramTroll);
            realSheepCount += 0;
            return;
        }
    }

    IEnumerator FinishLevel()
    {
        yield return new WaitForSeconds(5);
        GetComponent<PlayerInput>().enabled = false;
        levelFinishedUI.transform.Find("PlayerCount").GetComponent<TextMeshProUGUI>().text = PlayerCounter.ToString();
        levelFinishedUI.SetActive(true);
        yield return new WaitForSeconds(2);
        levelFinishedUI.transform.Find("RealCount").GetComponent<TextMeshProUGUI>().text = realSheepCount.ToString();
        levelFinishedUI.transform.Find("RealCount").gameObject.SetActive(true);
        yield return new WaitForSeconds(2);
        if (CheckScore())
        {
            levelFinishedUI.transform.Find("NextLevel").gameObject.SetActive(true);
        }
        levelFinishedUI.transform.Find("RetryLevel").gameObject.SetActive(true);
    }


    bool CheckScore()
    {
        switch(playerCounter - realSheepCount)
        {
            case < -3:
                levelFinishedUI.transform.Find("ScoreScreen").GetComponentInChildren<TextMeshProUGUI>().text = "You didn't sleep.";
                levelFinishedUI.transform.Find("ScoreScreen").gameObject.SetActive(true);
                return false;
            case -3:
                levelFinishedUI.transform.Find("ScoreScreen").GetComponentInChildren<TextMeshProUGUI>().text = "You got 5 hours of sleep.";
                levelFinishedUI.transform.Find("ScoreScreen").gameObject.SetActive(true);
                break;
            case -2:
                levelFinishedUI.transform.Find("ScoreScreen").GetComponentInChildren<TextMeshProUGUI>().text = "You got 6 hours of sleep.";
                levelFinishedUI.transform.Find("ScoreScreen").gameObject.SetActive(true);
                break;
            case -1:
                levelFinishedUI.transform.Find("ScoreScreen").GetComponentInChildren<TextMeshProUGUI>().text = "You got 7 hours of sleep.";
                levelFinishedUI.transform.Find("ScoreScreen").gameObject.SetActive(true);
                break;
            case 0:
                levelFinishedUI.transform.Find("ScoreScreen").GetComponentInChildren<TextMeshProUGUI>().text = "You got 8 hours of sleep!";
                levelFinishedUI.transform.Find("ScoreScreen").gameObject.SetActive(true);
                break;
            case 1:
                levelFinishedUI.transform.Find("ScoreScreen").GetComponentInChildren<TextMeshProUGUI>().text = "You got 9 hours of sleep.";
                levelFinishedUI.transform.Find("ScoreScreen").gameObject.SetActive(true);
                break;
            case 2:
                levelFinishedUI.transform.Find("ScoreScreen").GetComponentInChildren<TextMeshProUGUI>().text = "You got 10 hours of sleep.";
                levelFinishedUI.transform.Find("ScoreScreen").gameObject.SetActive(true);
                break;
            case 3:
                levelFinishedUI.transform.Find("ScoreScreen").GetComponentInChildren<TextMeshProUGUI>().text = "You got 11 hours of sleep.";
                levelFinishedUI.transform.Find("ScoreScreen").gameObject.SetActive(true);
                break;
            case > 3:
                levelFinishedUI.transform.Find("ScoreScreen").GetComponentInChildren<TextMeshProUGUI>().text = "You overslept.";
                levelFinishedUI.transform.Find("ScoreScreen").gameObject.SetActive(true);
                return false;
        }
        return true;
    }

    public enum LevelStage
    {
        START,
        GAMEPLAY,
        END
    }
}
