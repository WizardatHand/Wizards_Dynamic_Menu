using System;
using Godot;

namespace WizardsDynamicMenu.Utility;

/// <summary>Provides randomized pulse speed generation and behavioral timing helpers.</summary>
public class Pulse
{
    /// <summary>No pulse activity.</summary>
    public static readonly int Stopped = 0;

    /// <summary>Slowest pulse speed.</summary>
    public static readonly int Slowest = 1;

    /// <summary>Slower pulse speed.</summary>
    public static readonly int Slower = 2;

    /// <summary>Slow pulse speed.</summary>
    public static readonly int Slow = 4;

    /// <summary>Fast pulse speed.</summary>
    public static readonly int Fast = 8;

    /// <summary>Faster pulse speed.</summary>
    public static readonly int Faster = 16;

    /// <summary>Fastest pulse speed.</summary>
    public static readonly int Fastest = 32;

    /// <summary>Oblivious behavior timing range (60-100ms).</summary>
    public static readonly Tuple<int, int> BehaviorOblivious = new(60, 100);

    /// <summary>Lazy behavior timing range (30-50ms).</summary>
    public static readonly Tuple<int, int> BehaviorLazy = new(30, 50);

    /// <summary>Active behavior timing range (10-30ms).</summary>
    public static readonly Tuple<int, int> BehaviorActive = new(10, 30);

    /// <summary>Hyper behavior timing range (5-15ms).</summary>
    public static readonly Tuple<int, int> BehaviorHyper = new(5, 15);

    /// <summary>On-crack behavior timing range (1-10ms).</summary>
    public static readonly Tuple<int, int> BehaviorOnCrack = new(1, 10);

    private static readonly Random Random = new();

    /// <summary>Returns a random behavior delay from the specified timing range.</summary>
    public static int GetBehavior(Tuple<int, int> behavior) => Random.Next(behavior.Item1, behavior.Item2);

    /// <summary>Checks if a pulse speed flag is active based on randomization.</summary>
    public static bool IsPulse(int speed)
    {
        int pulse = Stopped;
        int seed = Random.Next(100);
        if (seed > 5)
            pulse |= Fastest;
        if (seed > 30)
            pulse |= Faster;
        if (seed % 2 == 0)
            pulse |= Fast;
        if (seed % 3 == 0)
            pulse |= Slow;
        if (seed > 80)
            pulse |= Slower;
        if (seed > 97)
            pulse |= Slowest;
        return (pulse & speed) > 0;
    }
}