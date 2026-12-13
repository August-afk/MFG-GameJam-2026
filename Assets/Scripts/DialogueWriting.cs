using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueWriting : MonoBehaviour
{
    [SerializeField] DialogueSettings dialogueSettings;
    [SerializeField] TextMeshProUGUI textBox;
    [SerializeField] GameManager gameManager;
    [SerializeField] Transform dream;
    [SerializeField] GameObject playerCounter;

    private void Awake()
    {
        gameManager = GetComponent<GameManager>();
    }

    void Start()
    {
        StartCoroutine(WriteStartDialogue());
    }

    IEnumerator WriteStartDialogue()
    {
        textBox.text = "";
        yield return new WaitForSeconds(1.5f);
        for(int i = 0; i < dialogueSettings.cutOffLine; i++)
        {
            if ((i == dialogueSettings.startDemoLine - 1 && dialogueSettings.startDemoLine != 0) || (i == dialogueSettings.cutOffLine - 1 && dialogueSettings.startDemoLine == 0)) StartCoroutine(EnterDream());
            if (i == dialogueSettings.startDemoLine) StartCoroutine(StartDemo());
            StartCoroutine(WriteText(dialogueSettings.lines[i]));
            yield return new WaitForSeconds(4);
        }
        gameManager.StartGame();
        StartCoroutine(WriteGameplayDialogue());
    }

    IEnumerator WriteGameplayDialogue()
    {
        for(int i = dialogueSettings.cutOffLine; i < dialogueSettings.lines.Length; i++)
        {
            yield return new WaitForSeconds(dialogueSettings.duringGameplayTimings[i - dialogueSettings.cutOffLine]);
            StartCoroutine(WriteText(dialogueSettings.lines[i]));
        }
    }

    IEnumerator WriteText(string text)
    {
        float duration = 1f;
        float timeElapsed = 0f;
        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;
            ConvertText(text.Substring(0, (int)Mathf.Ceil(Mathf.Lerp(0, text.Length, t))));
            timeElapsed += Time.deltaTime;
            yield return new WaitForFixedUpdate();
        }
        ConvertText(text);
        yield return new WaitForSeconds(3);
        textBox.text = "";
    }

    void ConvertText(string text)
    {
        text = text.Replace("[", "<color=\"red\">");
        text = text.Replace("]", "<color=\"white\">");
        textBox.text = text;
    }
    
    IEnumerator StartDemo()
    {
        for(int i = 0; i < dialogueSettings.demoAnimals.Length; i++)
        {
            yield return new WaitForSeconds(dialogueSettings.demoTimings[i]);
            gameManager.SpawnSpecificAnimal(dialogueSettings.demoAnimals[i]);
        }
    }

    IEnumerator EnterDream()
    {
        float duration = 1f;
        float timeElapsed = 0f;
        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;
            float reverseT = 1 - t;
            dream.position = new Vector2(Mathf.Lerp(7.07f, 20, reverseT), 1.66f);
            timeElapsed += Time.deltaTime;
            yield return new WaitForFixedUpdate();
        }
        dream.position = new Vector2(7.07f, 1.66f);
        playerCounter.SetActive(true);
    }

    public void SkipBeginning()
    {
        StopAllCoroutines();
        textBox.text = "";
        dream.position = new Vector2(7.07f, 1.66f);
        playerCounter.SetActive(true);
        gameManager.StartGame();
        StartCoroutine(WriteGameplayDialogue());
    }
}
