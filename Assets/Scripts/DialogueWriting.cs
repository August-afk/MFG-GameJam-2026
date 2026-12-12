using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueWriting : MonoBehaviour
{
    [SerializeField] DialogueSettings dialogueSettings;
    [SerializeField] TextMeshProUGUI textBox;
    [SerializeField] GameManager gameManager;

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
        for(int i = 0; i < dialogueSettings.cutOffLine; i++)
        {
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
}
