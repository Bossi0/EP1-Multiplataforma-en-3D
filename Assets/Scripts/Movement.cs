using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public void MoveTo(Vector3 target, float duration = 1)
    {
        StopAllCoroutines();
        StartCoroutine(To(target, duration));
    }

    private IEnumerator To(Vector3 target, float duration)
    {
        yield return null;

        float t = 0;
        Vector3 origin = transform.position;

        while (t < duration)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(origin, target, t / duration);

            yield return null;
        }
    }
}

