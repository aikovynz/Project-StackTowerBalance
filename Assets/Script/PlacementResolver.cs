
using UnityEngine;

public readonly struct PlacementResult
{
    public readonly bool Success;
    public readonly bool Perfect;
    public readonly float NewWidth;
    public readonly float NewCenterX;
    public readonly float TrimLeft;
    public readonly float TrimRight;

    public PlacementResult(
        bool success,
        bool perfect,
        float newWidth,
        float newCenterX,
        float trimLeft,
        float trimRight)
    {
        Success = success;
        Perfect = perfect;
        NewWidth = newWidth;
        NewCenterX = newCenterX;
        TrimLeft = trimLeft;
        TrimRight = trimRight;
    }
}

public static class PlacementResolver
{
    public const float MIN_OVERLAP = 0.02f;
    public const float PERFECT_TOLERANCE = 0.05f;
    public const float PERFECT_GROW = 0.06f;
    public const float BASE_WIDTH = 3.24f;

    public static PlacementResult Resolve(
        float baseCenterX,
        float baseWidth,
        float moveCenterX,
        float moveWidth,
        float perfectTolerance,
        float growPerPerfect)
    {
        float bl = baseCenterX - baseWidth * 0.5f;
        float br = baseCenterX + baseWidth * 0.5f;

        float ml = moveCenterX - moveWidth * 0.5f;
        float mr = moveCenterX + moveWidth * 0.5f;

        float ol = Mathf.Max(bl, ml);
        float or = Mathf.Min(br, mr);

        float overlap = or - ol;

        if (overlap <= MIN_OVERLAP)
        {
            return new PlacementResult(
                false, false, 0f, 0f, 0f, 0f);
        }

        float oc = (ol + or) * 0.5f;

        bool perfect =
            Mathf.Abs(oc - baseCenterX) <= perfectTolerance;

        if (perfect)
        {
            return new PlacementResult(
                true,
                true,
                Mathf.Min(baseWidth + growPerPerfect, BASE_WIDTH),
                baseCenterX,
                0f,
                0f
            );
        }

        return new PlacementResult(
            true,
            false,
            overlap,
            oc,
            Mathf.Max(0f, bl - ml),
            Mathf.Max(0f, mr - br)
        );
    }
}

