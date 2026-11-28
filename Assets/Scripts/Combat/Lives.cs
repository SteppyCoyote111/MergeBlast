using System;

// The cannon's hearts.
public class Lives
{
    public const int Max = 3;

    public int Count { get; private set; }
    public bool Hurt => Count < Max;

    public event Action<int> Changed;

    public void Reset() => Set(Max);
    public void Lose() => Set(Count - 1);
    public void Gain() => Set(Math.Min(Max, Count + 1));

    void Set(int n)
    {
        Count = n;
        Changed?.Invoke(Count);
    }
}
