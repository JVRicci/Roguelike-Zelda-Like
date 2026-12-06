using System;
using UnityEngine;

public class ResourceStat : MonoBehaviour
{
    [SerializeField] private float maxValue = 100f;

    public float MaxValue => maxValue;
    public float CurrentValue { get; private set; }
    public float Normalized => maxValue > 0f ? CurrentValue / maxValue : 0f;

    public event Action<float, float> OnValueChanged;

    protected virtual void Awake()
    {
        CurrentValue = maxValue;
    }

    public bool HasEnough(float amount) => CurrentValue >= amount;

    public virtual bool TryConsume(float amount)
    {
        if (amount <= 0f) return true;
        if (CurrentValue < amount) return false;

        SetValue(CurrentValue - amount);
        return true;
    }

    public virtual void Recover(float amount)
    {
        if (amount <= 0f) return;

        SetValue(CurrentValue + amount);
    }

    public void IncreaseMax(float bonus, bool alsoRecover = true)
    {
        maxValue += bonus;
        if (alsoRecover)
            SetValue(CurrentValue + bonus);
        else
            OnValueChanged?.Invoke(CurrentValue, maxValue);
    }

    protected void SetValue(float newValue)
    {
        float clamped = Mathf.Clamp(newValue, 0f, maxValue);
        if (Mathf.Approximately(clamped, CurrentValue)) return;

        CurrentValue = clamped;
        OnValueChanged?.Invoke(CurrentValue, maxValue);
    }
}