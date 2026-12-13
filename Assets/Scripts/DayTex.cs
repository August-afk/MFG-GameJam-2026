using System.Collections;
using UnityEngine;

public class DayTex : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(Die());
    }

    IEnumerator Die()
    {
        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
    }
}
