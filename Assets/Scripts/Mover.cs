using DG.Tweening;
using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private Vector3[] _wayPoints;
    [SerializeField] private float _duration;
    [SerializeField] private int _repeats;

    private void Start()
    {
        transform.DOPath(_wayPoints, _duration, PathType.Linear).SetLoops(_repeats).SetEase(Ease.Linear);
    }
}
