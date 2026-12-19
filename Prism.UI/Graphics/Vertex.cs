using System;
using System.Runtime.InteropServices;
using OpenTK.Mathematics;

namespace Prism.UI.Graphics
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Vertex
    {
        public Vector2 position;
        public Color4 color;
        public Vector2 uv0;

        public Vertex(Vector2 position, Vector2 uv0)
        {
            this.position = position;
            color = Color4.White;
            this.uv0 = uv0;
        }

        public Vertex(Vector2 position, Color4 color, Vector2 uv0)
        {
            this.position = position;
            this.color = color;
            this.uv0 = uv0;
        }
        
        public Vertex(float x, float y, Color4 color, float u, float v) : this(new Vector2(x, y), color, new Vector2(u, v)) { }
    }
}
