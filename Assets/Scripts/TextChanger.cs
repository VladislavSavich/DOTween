using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TextChanger : MonoBehaviour
{
    [SerializeField] private Text _text;
    [SerializeField] private float _duration;

    private float _delayMultiplier = 2f;

    private void Start()
    {
        _text.DOText("«¿Ã≈Õ»À».", _duration);
        _text.DOText("ƒŒ¡¿¬»À»", _duration).SetDelay(_duration).SetRelative();
        _text.DOText("«¿Ã≈Õ»À» — œ≈–≈¡Œ–ŒÃ", _duration, true, ScrambleMode.All).SetDelay(_duration * _delayMultiplier);
    }
}
