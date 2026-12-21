using System;
using OpenTK.Mathematics;

namespace Prism.UI.Extensions
{
    public static class Color4Extensions
    {
        extension(Color4)
        {
            public static Color4 Random()
            {
                Color4 v = new()
                {
                    R = System.Random.Shared.NextSingle(),
                    G = System.Random.Shared.NextSingle(),
                    B = System.Random.Shared.NextSingle(),
                    A = 1f
                };

                return v;
            }
        }
    }
}