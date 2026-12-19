using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace Prism.UI.Mathematics;

[Serializable]
[StructLayout(LayoutKind.Sequential)]
public struct Color32 : IEquatable<Color32>
{
    public byte r;

    public byte g;

    public byte b;

    public byte a;

    public Color32(byte r, byte g, byte b)
    {
        this.r = r;
        this.g = g;
        this.b = b;
        a = byte.MaxValue;
    }

    public Color32(byte r, byte g, byte b, byte a)
    {
        this.r = r;
        this.g = g;
        this.b = b;
        this.a = a;
    }

    public static Color32 white => new Color32(255, 255, 255);

    public static Color32 black => new Color32(0, 0, 0);

    public static Color32 clear => new Color32(0, 0, 0, 0);

    public static Color32 red => new Color32(255, 0, 0);

    public static Color32 green => new Color32(0, 255, 0);

    public static Color32 blue => new Color32(0, 0, 255);

    public static bool operator ==(Color32 l, Color32 r) => l.Equals(r);

    public static bool operator !=(Color32 l, Color32 r) => !l.Equals(r);
    
    public override readonly bool Equals(object? obj)
    {
        return obj is Color32 c && Equals(c);
    }

    public readonly bool Equals(Color32 other)
    {
        return 
            r == other.r &&
            g == other.g &&
            b == other.b &&
            a == other.a;
    }

    public override readonly int GetHashCode()
    {
        return HashCode.Combine(r, g, b, a);
    }

    public override readonly string ToString()
    {
        return $"({r}, {g}, {b}, {a})";
    }
}
