using System.Collections;
using UnityEngine;

public class GrabbedAnimal : Animal
{
    GameObject troll;

    private void Awake()
    {
        troll = transform.parent.Find("Troll").gameObject;
    }

    private void Start()
    {
        StartCoroutine(MultipleJumps());
    }

    IEnumerator MultipleJumps()
    {
        StartCoroutine(Jump(10, 8));
        yield return new WaitForSeconds(0.7f);
        StartCoroutine(Jump(8, 6));
        yield return new WaitForSeconds(0.7f);
        StartCoroutine(Jump(6, 4));
        yield return new WaitForSeconds(0.2f);
        troll.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(HalfJump(4, 1, 1, 2));
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(Fall());
    }

    IEnumerator Fall()
    {
        float duration = 1f;
        float timeElapsed = 0;
        while (timeElapsed < duration)
        {
            float t = 1 - (timeElapsed / duration);
            transform.position = new Vector2(2.5f, Mathf.Lerp(-3, 2, t));
            timeElapsed += Time.deltaTime;
            yield return new WaitForFixedUpdate();
        }
        transform.position = new Vector2(2.5f, -3);
        Destroy(transform.parent.gameObject);
    }

    IEnumerator HalfJump(float point1, float point2, float duration = 0.7f, float height = 1f)
    {
        duration -= 0.2f;
        float bottomY = 0;
        float koefficent = (1 / ((point1 - point2) / 2 * (point2 - point1) / 2)) * height;
        float timeElapsed = 0f;
        while (timeElapsed < duration / 2)
        {
            float t;
            if (point2 - point1 < 0)
            {
                t = 1 - (timeElapsed / duration);
                transform.position = new Vector2(Mathf.Lerp(point2, point1, t), transform.position.y);
            }
            else
            {
                t = timeElapsed / duration;
                transform.position = new Vector2(Mathf.Lerp(point1, point2, t), transform.position.y);
            }
            transform.position = new Vector2(transform.position.x, bottomY + koefficent * (transform.position.x - point1) * (transform.position.x - point2));
            transform.right = (new Vector2(1, -2 * transform.position.x + point1 + point2)).normalized;
            timeElapsed += Time.deltaTime;
            yield return new WaitForFixedUpdate();
        }
        transform.position = new Vector2((point2 + point1) / 2, bottomY + height);
    }
}
