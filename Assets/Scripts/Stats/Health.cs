using System;
using UnityEngine;

public class Health : ResourceStat
{
    public bool IsDead => CurrentValue <= 0f;
    public bool IsInvulnerable { get; set; }

    public event Action OnDied;

    public void ApplyDamage(float amount)
    {
        if (IsDead || IsInvulnerable || amount <= 0f) return;

        SetValue(CurrentValue - amount);

        if (IsDead)
        {
            OnDied?.Invoke();
        }
    }
}