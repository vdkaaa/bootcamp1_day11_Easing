using System;
using System.Numerics;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Día 11: EASING ===\n");

        // Test de easing
        float[] tests = { 0f, 0.25f, 0.5f, 0.75f, 1f };

        Console.WriteLine("EaseIn:");
        foreach (float t in tests)
            Console.WriteLine($"{t} -> {EaseIn(t)}");

        Console.WriteLine("\nEaseOut:");
        foreach (float t in tests)
            Console.WriteLine($"{t} -> {EaseOut(t)}");

        Console.WriteLine("\nSmoothStep:");
        foreach (float t in tests)
            Console.WriteLine($"{t} -> {SmoothStep(t)}");

        Console.WriteLine("\nLerp con SmoothStep:");
        for (float t = 0; t <= 1; t += 0.2f)
        {
            float value = EaseLerp(0, 10, t, SmoothStep);
            Console.WriteLine($"t={t:F2}  value={value:F2}");
        }

        Console.WriteLine("\nMini-Challenge: Animación UI");

        UIAnimator anim = new UIAnimator(0, 100, 2f, SmoothStep);

        float dt = 0.2f;

        while (!anim.IsFinished)
        {
            float v = anim.Update(dt);
            Console.WriteLine($"Valor animado: {v:F2}");
            Thread.Sleep(100);
        }

    }

    static float Lerp(float a, float b, float t)
        => a + (b - a) * t;

    static float EaseIn(float t)
        => t * t;

    static float EaseOut(float t)
        => t * (2 - t);

    static float SmoothStep(float t)
        => t * t * (3 - 2 * t);

    static float EaseLerp(float a, float b, float t, Func<float, float> ease)
    {
        return Lerp(a, b, ease(t));
    }
}


class UIAnimator
{
    float start;
    float end;
    float duration;
    float elapsed;
    Func<float, float> easing;

    public UIAnimator(float a, float b, float dur, Func<float, float> ease)
    {
        start = a;
        end = b;
        duration = dur;
        easing = ease;
        elapsed = 0;
    }

    public float Update(float dt)
    {
        elapsed += dt;

        float t = elapsed / duration;
        if (t > 1) t = 1;

        float easedT = easing(t);
        return start + (end - start) * easedT;
    }

    public bool IsFinished => elapsed >= duration;
}

