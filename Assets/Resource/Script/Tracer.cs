using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tracer : MonoBehaviour
{
    LineRenderer lr;

    private void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.positionCount = 2;
        gameObject.SetActive(false);
    }

    public void Play(Vector3 start, Vector3 end, float showTime = 0.03f)
    {
        StopAllCoroutines();
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);
        gameObject.SetActive(true);
        StartCoroutine(ShowThenHide(showTime));
    }
    IEnumerator ShowThenHide(float t)
    {
        yield return new WaitForSeconds(t);
        gameObject.SetActive(false);
    }
}
