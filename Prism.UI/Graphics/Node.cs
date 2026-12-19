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
    public class Node : IEnumerable<Node>
    {
        #region Parent-child relation

        private readonly List<Node> children = [];

        public int ChildCount => children.Count;

        public Node? Parent { get; internal set; }

        public Node Root => Parent == null ? this : Parent.Root;

        public List<Node> Children { get => children; set => value.ForEach(Add); }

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
        
        public Color4 backgroundColor;

        public Vector2 layoutPosition { get; internal set; }

        public Vector2 layoutSize { get; internal set; }

        public bool DependsOnParentSize => relativeSizeAxes != Axes.None || anchor != Anchor.TopLeft;

        #endregion

        #region Enumeration

        public Node this[int i] => children[i];

        public IEnumerator<Node> GetEnumerator()
        {
            foreach (Node node in children)
                yield return node;
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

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
