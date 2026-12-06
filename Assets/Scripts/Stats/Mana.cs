using UnityEngine;

public class Mana : ResourceStat
{
    [SerializeField] private float regenRate = 5f;

    private void Update()
    {
        if (regenRate <= 0f || CurrentValue >= MaxValue) return;

        Recover(regenRate * Time.deltaTime);
    }
}