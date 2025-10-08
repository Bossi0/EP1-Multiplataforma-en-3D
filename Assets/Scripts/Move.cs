using System.Collections;
using UnityEngine;


public class Move : MonoBehaviour
{
    private RectTransform _rectTransform = null;

    [SerializeField] private float Duration = 1.0f;

    private void Awake()
    {
        _rectTransform = transform as RectTransform;
    }

    public void MoveX(float value)
    {
        StopAllCoroutines();
        StartCoroutine(Movement(Vector2.right * value));
    }

        private IEnumerator Movement(Vector2 target)
    {
        yield return null;

        float t = 0;
        Vector2 origin = _rectTransform.anchoredPosition;
        

        while (t < Duration)
        {
            t += Time.deltaTime;
            _rectTransform.anchoredPosition = Vector2.Lerp(origin, target, t / Duration);

            yield return null;
        }
    }
}
