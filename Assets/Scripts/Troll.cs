using System.Collections;
using UnityEngine;

public class Troll : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(GrabAnimal());
    }

    IEnumerator GrabAnimal()
    {
        float duration = 1f;
        float timeElapsed = 0f;
        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;
            transform.position = new Vector2(2.5f, Mathf.Lerp(-3, 2, t));
            timeElapsed += Time.deltaTime;
            yield return new WaitForFixedUpdate();
        }
        transform.position = new Vector2(2, 2);
        timeElapsed = 0;
        while (timeElapsed < duration)
        {
            float t = 1 - (timeElapsed / duration);
            transform.position = new Vector2(2.5f, Mathf.Lerp(-3, 2, t));
            timeElapsed += Time.deltaTime;
            yield return new WaitForFixedUpdate();
        }
        transform.position = new Vector2(2, -3);
        Destroy(gameObject);
    }
}
