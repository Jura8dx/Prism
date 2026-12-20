using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Prism.UI.Resources;
using Prism.UI.Mathematics;

namespace Prism.UI.Graphics
{
    public class Node : IEnumerable<Node>, IDisposable
    {
        #region Parent-child relation

        private readonly List<Node> m_Children = [];

        public int childCount => m_Children.Count;
        
        public Node? parent { get; internal set; }
        
        public Node root => parent == null ? this : parent.root;
        
        public List<Node> children { get => m_Children; set => value.ForEach(Add); }

        public Node this[int i] => m_Children[i];

        public IEnumerator<Node> GetEnumerator()
        {
            foreach (Node node in m_Children)
                yield return node;
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        #endregion

        #region OpenGL context & graphics

        internal int vertexBufferObject { get; private set; }
        
        internal int vertexArrayObject { get; private set; }
        
        internal int elementBufferObject { get; private set; }

        private bool disposed = false;

        private bool hasGeometry = false;

        private Vertex[] quad = new Vertex[4];

        private static uint[] indices = [0, 1, 2, 2, 3, 0];

        #endregion

        #region Layout Settings

        public float x;

        public float y;

        public float width;

        public float height;

        public Vector2 position
        {
            get { return (x, y); }
            set
            {
                if (value.X != x) x = value.X;
                if (value.Y != y) y = value.Y;
            }
        }

        public Vector2 size
        {
            get { return (width, height); }
            set
            {
                if (value.X != width) width = value.X;
                if (value.Y != height) height = value.Y;
            }
        }
        
        // x, y, z, w -> top, right, bottom, left
        public Vector4 margin;
        
        public Vector4 padding;

        public Anchor origin = Anchor.TopLeft;

        public Anchor anchor = Anchor.TopLeft;

        public Axes relativeSizeAxes;
        
        public bool needsGeometry = false;

        public Texture2D? texture;

        public Color4 backgroundColor;

        public Vector2 layoutPosition { get; internal set; }

        public Vector2 layoutSize { get; internal set; }
        
        #endregion
        
        public void Add(Node child)
        {
            ArgumentNullException.ThrowIfNull(child);

            if (ReferenceEquals(this, child))
                throw new InvalidOperationException("A node may not be its own child.");

            for (Node? node = this; node != null; node = node.parent)
            {
                if (ReferenceEquals(child, node))
                    throw new InvalidOperationException("A node may not be added to one of its own descendants.");
            }

            child.parent?.Remove(child);
            child.parent = this;
            m_Children.Add(child);
        }

        public void Remove(Node child)
        {
            if (m_Children.Remove(child))
            {
                child.parent = null;
            }
        }

        internal void UpdateGeometry()
        {
            quad[0] = new Vertex(layoutPosition, backgroundColor, Vector2.UnitY);
            quad[1] = new Vertex(layoutPosition.X, layoutPosition.Y + layoutSize.Y, backgroundColor, 0f, 0f);
            quad[2] = new Vertex(layoutPosition.X + layoutSize.X, layoutPosition.Y + layoutSize.Y, backgroundColor, 1f, 0f);
            quad[3] = new Vertex(layoutPosition.X + layoutSize.X, layoutPosition.Y, backgroundColor, 1f, 1f);

            int stride = Unsafe.SizeOf<Vertex>();

            if (hasGeometry)
            {
                GL.BindBuffer(BufferTarget.ArrayBuffer, vertexBufferObject);
                GL.BufferSubData(BufferTarget.ArrayBuffer, IntPtr.Zero, quad.Length * stride, quad);
                return;
            }

            vertexArrayObject = GL.GenVertexArray();
            GL.BindVertexArray(vertexArrayObject);

            vertexBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, vertexBufferObject);
            GL.BufferData(BufferTarget.ArrayBuffer, quad.Length * stride, quad, BufferUsageHint.StaticDraw);

            elementBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, elementBufferObject);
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
            GL.DeleteVertexArray(vertexArrayObject);

            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
            GL.DeleteBuffer(vertexBufferObject);

            vertexArrayObject = 0;
            vertexBufferObject = 0;
            disposed = true;

            GC.SuppressFinalize(this);
        }
    }

    /// <summary>
    /// These flags describe what parts of the node are 'dirty' and need to be re-calculated.
    /// </summary>
    [Flags]
    public enum Invalidation
    {
        /// <summary>
        /// Marks this node's geometry and layout as valid.
        /// </summary>
        None = 0,

        /// <summary>
        /// Marks the geometry of this node as invalid.
        /// </summary>
        Geometry = 1 << 0,

        /// <summary>
        /// Marks only this node's layout as invalid.
        /// A layout recalculation require a geometry refresh, so both get recalculated.
        /// </summary>
        Layout = 1 << 1,
    }

    /// <summary>
    /// Specifies a point from the standard 9 points on a rectangle.
    /// </summary>
    [Flags]
    public enum Anchor
    {
        TopLeft = x0 | y0,
        TopCenter = x1 | y0,
        TopRight = x2 | y0,
        MiddleLeft = x0 | y1,
        MiddleCenter = x1 | y1,
        MiddleRight = x2 | y1,
        BottomLeft = x0 | y2,
        BottomCenter = x1 | y2,
        BottomRight = x2 | y2,
        
        x0 = 1 << 0,
        x1 = 1 << 1,
        x2 = 1 << 2,

        y0 = 1 << 3,
        y1 = 1 << 4,
        y2 = 1 << 5,
    }

    [Flags]
    public enum Axes
    {
        None = 0,
        X = 1,
        Y = 1 << 1,
        Both = X | Y
    }
}
