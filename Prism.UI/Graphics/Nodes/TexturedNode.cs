using System;
using System.Runtime.CompilerServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Prism.UI.Graphics;

namespace Prism.UI.Graphics.Nodes
{
    public class TexturedNode : Node, IDisposable
    {
        public Texture2D? texture;

        #region OpenGL context & graphics

        internal int VertexBufferObject { get; private set; }

        internal int VertexArrayObject { get; private set; }

        internal int ElementBufferObject { get; private set; }

        private bool disposed = false;

        private bool hasGeometry = false;

        private Vertex[] quad = new Vertex[4];

        private static uint[] indices = [0, 1, 2, 2, 3, 0];

        #endregion

        internal void UpdateGeometry()
        {
            quad[0] = new Vertex(layoutPosition, backgroundColor, Vector2.UnitY);
            quad[1] = new Vertex(layoutPosition.X, layoutPosition.Y + layoutSize.Y, backgroundColor, 0f, 0f);
            quad[2] = new Vertex(layoutPosition.X + layoutSize.X, layoutPosition.Y + layoutSize.Y, backgroundColor, 1f, 0f);
            quad[3] = new Vertex(layoutPosition.X + layoutSize.X, layoutPosition.Y, backgroundColor, 1f, 1f);

            int stride = Unsafe.SizeOf<Vertex>();

            if (hasGeometry)
            {
                GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
                GL.BufferSubData(BufferTarget.ArrayBuffer, IntPtr.Zero, quad.Length * stride, quad);
                return;
            }

            VertexArrayObject = GL.GenVertexArray();
            GL.BindVertexArray(VertexArrayObject);

            VertexBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
            GL.BufferData(BufferTarget.ArrayBuffer, quad.Length * stride, quad, BufferUsageHint.StaticDraw);

            ElementBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ElementBufferObject);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.StaticDraw);

            // position
            GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, stride, 0);
            GL.EnableVertexAttribArray(0);

            // color
            GL.VertexAttribPointer(1, 4, VertexAttribPointerType.Float, false, stride, 2 * sizeof(float));
            GL.EnableVertexAttribArray(1);

            // uv0
            GL.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, stride, 6 * sizeof(float));
            GL.EnableVertexAttribArray(2);

            hasGeometry = true;
        }

        public void Dispose()
        {
            if (disposed) return;

            GL.BindVertexArray(0);
            GL.DeleteVertexArray(VertexArrayObject);

            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.DeleteBuffer(VertexBufferObject);

            VertexArrayObject = 0;
            VertexBufferObject = 0;
            disposed = true;

            GC.SuppressFinalize(this);
        }
    }
}