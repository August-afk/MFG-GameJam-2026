using UnityEngine;
using System.Collections;

public class Wolf : MonoBehaviour
{
    Animator animator;
    AudioSource audioSource;
    [SerializeField] AudioClip chompSound;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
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
        yield return new WaitForSeconds(0.7f);
        StartCoroutine(Jump(4, 1, 1, 2));
        yield return new WaitForSeconds(1f);
        StartCoroutine(Jump(1, -1));
        yield return new WaitForSeconds(0.7f);
        StartCoroutine(Jump(-1, -3));
        yield return new WaitForSeconds(0.7f);
        StartCoroutine(Jump(-3, -5));
        yield return new WaitForSeconds(0.7f);
        audioSource.PlayOneShot(chompSound);
        yield return new WaitForSeconds(0.2f);
        audioSource.PlayOneShot(chompSound);
        yield return new WaitForSeconds(0.3f);
        Destroy(gameObject);
    }
    public IEnumerator Jump(float point1, float point2, float duration = 0.7f, float height = 1f)
    {
        duration -= 0.2f;
        float bottomY = 0;
        float koefficent = (1 / ((point1 - point2) / 2 * (point2 - point1) / 2)) * height;
        float timeElapsed = 0f;
        while (timeElapsed < duration)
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
        StartCoroutine(Land(point1, point2));
    }

    IEnumerator Land(float point1, float point2)
    {
        //if(Random.Range(0, 5) == 0)
        AudioHandler.GetStepSound();
        animator.SetBool("isBend", true);
        float duration = 0.2f;
        float timeElapsed = 0f;
        while (timeElapsed < duration)
        {
            float t;
            if (point2 - point1 < 0)
            {
                t = 1 - (timeElapsed / duration);
            }
            else
            {
                t = timeElapsed / duration;
            }
            transform.rotation = Quaternion.Euler(0, 0, Mathf.LerpAngle(-60, 60, t));
            timeElapsed += Time.deltaTime;
            yield return new WaitForFixedUpdate();
        }
        animator.SetBool("isBend", false);
    }
}
