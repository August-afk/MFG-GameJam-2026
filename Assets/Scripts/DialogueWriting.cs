using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueWriting : MonoBehaviour
{
    [SerializeField] DialogueSettings dialogueSettings;
    [SerializeField] TextMeshProUGUI textBox;
    void Start()
    {
        StartCoroutine(WriteStartDialogue());
    }

    IEnumerator WriteStartDialogue()
    {
        for(int i = 0; i <= dialogueSettings.cutOffLine; i++)
        {
            if (i == dialogueSettings.startDemoLine) StartCoroutine(StartDemo());
            float duration = 1f;
            float timeElapsed = 0f;
            while (timeElapsed < duration)
            {
                float t = timeElapsed / duration;
                WriteText(dialogueSettings.lines[i].Substring(0, (int)Mathf.Ceil(Mathf.Lerp(0, dialogueSettings.lines[i].Length, t))));
                timeElapsed += Time.deltaTime;
                yield return new WaitForFixedUpdate();
            }
            WriteText(dialogueSettings.lines[i]);
            yield return new WaitForSeconds(3);
        }
        yield return new WaitForSeconds(2);
        textBox.text = "";
    }

    void WriteText(string text)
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
            Instantiate(dialogueSettings.demoAnimals[i]);
        }
    }
}
