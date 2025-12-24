using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ChangePostProcessing : MonoBehaviour
{
    [SerializeField] private Volume volume;
    [SerializeField] private AnimationCurve bloomIntensityAnimationCurve;
    [SerializeField] private AnimationCurve saturationAnimationCurve;

    private float _bloomIntensityLastTime;
    private float _saturationLastTime;
    private Bloom _bloom;
    private ColorAdjustments _colorAdjustments;

    private void Awake()
    {
        volume.profile.TryGet(out _bloom);
        volume.profile.TryGet(out _colorAdjustments);
    }

    private void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            _bloomIntensityLastTime = Time.realtimeSinceStartup;
        }
        if (Keyboard.current.yKey.wasPressedThisFrame)
        {
            _saturationLastTime = Time.realtimeSinceStartup;
        }
        
        float bloomIntensity = bloomIntensityAnimationCurve.Evaluate(Time.realtimeSinceStartup - _bloomIntensityLastTime);
        _bloom.intensity.value = bloomIntensity;
        
        float saturation = saturationAnimationCurve.Evaluate(Time.realtimeSinceStartup - _saturationLastTime);
        _colorAdjustments.saturation.value = saturation;
    }
}
