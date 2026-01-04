using DG.Tweening;
using System.Collections;
using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    [SerializeField] private Material _material;
    [SerializeField] private float _duration;
    [SerializeField] private float _delay;

    private void Start()
    {
        StartCoroutine(SwapColor());
    }

    private IEnumerator SwapColor()
    {
        WaitForSeconds delay = new WaitForSeconds(_delay);

        while (enabled)
        {
            _material.DOColor(Random.ColorHSV(), _duration).SetEase(Ease.Linear);

            yield return delay;
        }
    }
}
