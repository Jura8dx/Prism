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
        
        private readonly List<Node> children = [];

        public int ChildCount => children.Count;
        
        public Node? Parent { get; internal set; }
        
        public Node Root => Parent == null ? this : Parent.Root;
        
        public List<Node> Children { get => children; set => value.ForEach(Add); }

        public Node this[int i] => children[i];

        public IEnumerator<Node> GetEnumerator()
        {
            foreach (Node node in children)
                yield return node;
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        #endregion

        #region OpenGL context & graphics

        internal int VertexBufferObject { get; set; }
        
        internal int VertexArrayObject { get; set; }
        
        internal int ElementBufferObject { get; set; }

        protected bool disposed = false;

        protected bool hasGeometry = false;

        public Vertex[]? Vertices { get; internal set; }
        
        public uint[]? Indices { get; internal set; }

        #endregion

        #region Layout Settings

        public float x;

        public float y;

        public float width;

        public float height;

        public Vector2 Position
        {
            get { return (x, y); }
            set
            {
                if (value.X != x) x = value.X;
                if (value.Y != y) y = value.Y;
            }
        }

        public Vector2 Size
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
        
        public Shader? shader;

        public Color4 backgroundColor;

        public Vector2 LayoutPosition { get; internal set; }
        
        public Vector2 LayoutSize { get; internal set; }
        
        #endregion
        
        public void Add(Node child)
        {
            ArgumentNullException.ThrowIfNull(child);

            if (ReferenceEquals(this, child))
                throw new InvalidOperationException("A node may not be its own child.");

            for (Node? node = this; node != null; node = node.Parent)
            {
                if (ReferenceEquals(child, node))
                    throw new InvalidOperationException("A node may not be added to one of its own descendants.");
            }

            child.Parent?.Remove(child);
            child.Parent = this;
            children.Add(child);
        }

        public void Remove(Node child)
        {
            if (children.Remove(child))
            {
                child.Parent = null;
            }
        }

        internal virtual void UpdateGeometry()
        {
            if(Vertices == null)
            {
                Indices = [0, 1, 2, 2, 3, 0];
                Vertices = new Vertex[4];
            }
            
            Vertices[0] = new Vertex(LayoutPosition, backgroundColor, Vector2.UnitY);
            Vertices[1] = new Vertex(LayoutPosition.X, LayoutPosition.Y + LayoutSize.Y, backgroundColor, 0f, 0f);
            Vertices[2] = new Vertex(LayoutPosition.X + LayoutSize.X, LayoutPosition.Y + LayoutSize.Y, backgroundColor, 1f, 0f);
            Vertices[3] = new Vertex(LayoutPosition.X + LayoutSize.X, LayoutPosition.Y, backgroundColor, 1f, 1f);

            int stride = Unsafe.SizeOf<Vertex>();

            if (hasGeometry)
            {
                GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
                GL.BufferSubData(BufferTarget.ArrayBuffer, IntPtr.Zero, Vertices.Length * stride, Vertices);
                return;
            }

            VertexArrayObject = GL.GenVertexArray();
            GL.BindVertexArray(VertexArrayObject);

            VertexBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);
            GL.BufferData(BufferTarget.ArrayBuffer, Vertices.Length * stride, Vertices, BufferUsageHint.StaticDraw);

            ElementBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ElementBufferObject);
            GL.BufferData(BufferTarget.ElementArrayBuffer, Indices.Length * sizeof(uint), Indices, BufferUsageHint.StaticDraw);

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
