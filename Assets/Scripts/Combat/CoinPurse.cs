using System;
using UnityEngine;

// Coins earned during one battle; fractional rewards accumulate until they make a whole coin.
public class CoinPurse
{
    const float CoinDivider = 10f;

    float _fraction;

    public int Total { get; private set; }

    public event Action<int, Vector2> Earned; // amount, world position

    public void Reset() { Total = 0; _fraction = 0f; }

    public void RewardBreak(Ball b) => Add(b.Value * Upgrades.CoinMult / CoinDivider, b.Pos);

    void Add(float amount, Vector2 at)
    {
        _fraction += amount;
        int n = Mathf.FloorToInt(_fraction);
        if (n <= 0) return;
        _fraction -= n;
        Total += n;
        Earned?.Invoke(n, at);
    }
}
