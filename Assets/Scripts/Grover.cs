using DG.Tweening;
using UnityEngine;

public class Grover : MonoBehaviour
{
    [SerializeField] private Vector3 _scale;
    [SerializeField] private float _duration;
    [SerializeField] private int _repeats;

    private void Start()
    {
        transform.DOScale(_scale, _duration).SetLoops(_repeats).SetEase(Ease.Linear);
    }
}
