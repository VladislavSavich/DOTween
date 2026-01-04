using DG.Tweening;
using UnityEngine;

public class Rotater : MonoBehaviour
{
    [SerializeField] private Vector3 _position;
    [SerializeField] private float _duration;
    [SerializeField] private int _repeats;
    [SerializeField] private RotateMode _rotateMode;

    private void Start()
    {
        transform.DORotate(_position, _duration, _rotateMode).SetLoops(_repeats).SetEase(Ease.Linear);
    }
}
