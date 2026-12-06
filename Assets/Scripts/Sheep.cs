using System.Collections;
using UnityEngine;

public class Sheep : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(MultipleJumps());
    }

    IEnumerator MultipleJumps()
    {
        StartCoroutine(Jump(4, 3));
        yield return new WaitForSeconds(1);
        StartCoroutine(Jump(3, 4));

    }
    IEnumerator Jump(float point1, float point2, float duration = 1, float height = 2f)
    {
        float bottomY = transform.position.y;
        float koefficent = (1 / ((point1 - point2) / 2 * (point2 - point1) / 2)) * height;
        float timeElapsed = 0f;
        while(timeElapsed < duration)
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
        transform.position = new Vector2(point2, bottomY);
    }
}
