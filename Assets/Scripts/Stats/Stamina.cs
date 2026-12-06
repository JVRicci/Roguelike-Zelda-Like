using UnityEngine;

public class Stamina : ResourceStat
{
    [SerializeField] private float regenRate = 25f;
    [SerializeField] private float regenDelay = 0.0f;

    private float regenTimer;

    public override bool TryConsume(float amount)
    {
        if (!base.TryConsume(amount)) return false;

        regenTimer = regenDelay;
        return true;
    }

    private void Update()
    {
        if (CurrentValue >= MaxValue) return;

        if (regenTimer > 0f)
        {
            regenTimer -= Time.deltaTime;
            return;
        }

        Recover(regenRate * Time.deltaTime);
    }

}