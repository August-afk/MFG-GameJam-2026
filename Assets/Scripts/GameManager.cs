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
    [SerializeField] GameObject skipButton;
    [SerializeField] TextMeshProUGUI demoCounter;
    AudioSource audioSource;
    int realSheepCount;
    [SerializeField] Animator animatorGuy;
    bool isThinking = false;

    float timeUntilNextSpawn;
    float maxSpawnInterval = 5, minSpawnInterval = 3;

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

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        levelTime = stageSettings.stageLength;
    }

    [Preserve]
    void OnMainCounterAdd(InputValue value)
    {
        StartCoroutine(MakeGuyThink());
        PlayerCounter += (int)value.Get<float>();
    }

    IEnumerator MakeGuyThink()
    {
        animatorGuy.SetBool("isThinking", true);
        yield return new WaitForSeconds(2);
        animatorGuy.SetBool("isThinking", false);
    }

    public void StartGame()
    {
        skipButton.SetActive(false);
        PlayerCounter = 0;
        realSheepCount = 0;
        levelStageEnum = LevelStage.GAMEPLAY;
        sheepCounterText.color = Color.white;
        StartCoroutine(IncreaseSpeedOverTime());
    }

    private void FixedUpdate()
    {
        if(levelStageEnum == LevelStage.START)
        {
            demoCounter.gameObject.SetActive(true);
            demoCounter.text = "Real Count: " + realSheepCount;
        }
        else
        {
            demoCounter.gameObject.SetActive(false);
        }
        if (levelStageEnum == LevelStage.GAMEPLAY)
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
            minSpawnInterval = (maxSpawnInterval - 2f < 0.5f) ? 0.5f : maxSpawnInterval - 2f;
        }
    }

    int SpawnAnimal()
    {
        timeUntilNextSpawn = Random.Range(minSpawnInterval, maxSpawnInterval);
        // random number between zero and total probability
        int rand = Random.Range(1, 6);
        int trollChance = (stageSettings.Troll) ? Random.Range(1, 6) : 0;
        int soundChance = Random.Range(1, 21);
        // check if animal is true
        if (stageSettings.Pigs)
        {
            if(rand <= 1)
            {
                if (soundChance == 1)
                {
                    audioSource.PlayOneShot(animalPrefabs.pigSounds[(int)Mathf.Floor(Random.Range(0, animalPrefabs.pigSounds.Length))]);
                }
                if (trollChance == 1)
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
                if (soundChance == 1)
                {
                    audioSource.PlayOneShot(animalPrefabs.wolfSounds[(int)Mathf.Floor(Random.Range(0, animalPrefabs.wolfSounds.Length))]);
                }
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
        if (soundChance == 1)
        {
            audioSource.PlayOneShot(animalPrefabs.sheepSounds[(int)Mathf.Floor(Random.Range(0, animalPrefabs.sheepSounds.Length))]);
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
        GameObject scoreScreen = levelFinishedUI.transform.Find("ScoreScreen").gameObject;
        switch(playerCounter - realSheepCount)
        {
            case < -3:
                scoreScreen.transform.Find("SleepTime").GetComponent<TextMeshProUGUI>().text = "You didn't sleep.";
                scoreScreen.transform.Find("Very Little").gameObject.SetActive(true);
                scoreScreen.SetActive(true);
                return false;
            case -3:
                scoreScreen.transform.Find("SleepTime").GetComponent<TextMeshProUGUI>().text = "You got 5 hours of sleep. Aim for 8 hours.";
                scoreScreen.transform.Find("Little").gameObject.SetActive(true);
                scoreScreen.SetActive(true);
                break;
            case -2:
                scoreScreen.transform.Find("SleepTime").GetComponent<TextMeshProUGUI>().text = "You got 6 hours of sleep. Aim for 8 hours.";
                scoreScreen.transform.Find("Little").gameObject.SetActive(true);
                scoreScreen.SetActive(true);
                break;
            case -1:
                scoreScreen.transform.Find("SleepTime").GetComponent<TextMeshProUGUI>().text = "You got 7 hours of sleep. Aim for 8 hours.";
                scoreScreen.transform.Find("Little").gameObject.SetActive(true);
                scoreScreen.SetActive(true);
                break;
            case 0:
                scoreScreen.transform.Find("SleepTime").GetComponent<TextMeshProUGUI>().text = "You got 8 hours of sleep!";
                scoreScreen.transform.Find("Perfect").gameObject.SetActive(true);
                scoreScreen.SetActive(true);
                break;
            case 1:
                scoreScreen.transform.Find("SleepTime").GetComponent<TextMeshProUGUI>().text = "You got 9 hours of sleep. Aim for 8 hours.";
                scoreScreen.transform.Find("Much").gameObject.SetActive(true);
                scoreScreen.SetActive(true);
                break;
            case 2:
                scoreScreen.transform.Find("SleepTime").GetComponent<TextMeshProUGUI>().text = "You got 10 hours of sleep. Aim for 8 hours.";
                scoreScreen.transform.Find("Much").gameObject.SetActive(true);
                scoreScreen.SetActive(true);
                break;
            case 3:
                scoreScreen.transform.Find("SleepTime").GetComponent<TextMeshProUGUI>().text = "You got 11 hours of sleep. Aim for 8 hours.";
                scoreScreen.transform.Find("Much").gameObject.SetActive(true);
                scoreScreen.SetActive(true);
                break;
            case > 3:
                scoreScreen.transform.Find("SleepTime").GetComponent<TextMeshProUGUI>().text = "You overslept.";
                scoreScreen.transform.Find("Too Much").gameObject.SetActive(true);
                scoreScreen.SetActive(true);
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
