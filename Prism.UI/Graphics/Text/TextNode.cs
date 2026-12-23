using System;
using System.Runtime.CompilerServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Prism.UI.Extensions;
using Prism.UI.Graphics.Layout;
using Prism.UI.Mathematics;
using Prism.UI.Resources;

namespace Prism.UI.Graphics.Text
{
    public class TextNode : Node
    {
        public IFont Font { get; }
        
        public float FontSize { get; }
        
        public float ScaleFactor { get; }
        
        public string Text { get; }
        
        public float characterSpacing = 0f;
        
        public Anchor textAlignment = Anchor.TopLeft;
        
        public TextNode(string text, IFont font, float fontSize)
        {
            Text = text;
            FontSize = fontSize;
            Font = font;
            ScaleFactor = fontSize / Font.OriginalFontSize;
            
            texture = Font.Texture;
            shader = ResourceStore.shaders["ui-text"];
            needsGeometry = true;
            
            Indices = new uint[6 * Text.Length];
            for(uint i = 0; i < Text.Length; i++)
            {
                uint v = i * 6;
                uint q = i * 4;
                Indices[v + 0] = q + 0;
                Indices[v + 1] = q + 1;
                Indices[v + 2] = q + 2;
                Indices[v + 3] = q + 2;
                Indices[v + 4] = q + 3;
                Indices[v + 5] = q + 0;
            }
        }
        
        internal override void UpdateGeometry()
        {
            Vertices ??= new Vertex[4 * Text.Length];
            
            // Defaults to top-left alignment
            Rect bounds = new(LayoutPosition.X, LayoutPosition.Y, 0f, FontSize);
            foreach(char c in Text)
            {
                BitmapGlyph glyph = Font.Glyphs[c];
                if(glyph != null) bounds.width += glyph.xadvance * ScaleFactor + characterSpacing;
            }
            
            // Center X
            if (textAlignment.HasFlagFast(Anchor.x1)) bounds.x = LayoutPosition.X + LayoutSize.X * 0.5f - bounds.width * 0.5f;
            
            // Right X
            if (textAlignment.HasFlagFast(Anchor.x2)) bounds.x = LayoutPosition.X + LayoutSize.X - bounds.width;
            
            // Center Y
            if (textAlignment.HasFlagFast(Anchor.y1)) bounds.y = LayoutPosition.Y + LayoutSize.Y * 0.5f - bounds.height * 0.5f;
            
            // Bottom Y
            if (textAlignment.HasFlagFast(Anchor.y2)) bounds.y = LayoutPosition.Y + LayoutSize.Y - bounds.height;
            
            float xadv = 0f;
            for(int i = 0, v = 0; i < Text.Length; i++, v += 4)
            {
                BitmapGlyph glyph = Font.Glyphs[Text[i]];
                
                if(glyph == null) continue;
                
                float xoffset = glyph.xoffset * ScaleFactor;
                float yoffset = glyph.yoffset * ScaleFactor;
                
                float xmin = bounds.x + xadv + xoffset;
                float xmax = bounds.x + xadv + glyph.width * ScaleFactor + xoffset;
                
                float ymin = bounds.y + glyph.height * ScaleFactor + yoffset;
                float ymax = bounds.y + yoffset;
                
                Vertices[v + 0] = new Vertex(xmin, ymax, backgroundColor, glyph.xmin, glyph.ymax);
                Vertices[v + 1] = new Vertex(xmin, ymin, backgroundColor, glyph.xmin, glyph.ymin);
                Vertices[v + 2] = new Vertex(xmax, ymin, backgroundColor, glyph.xmax, glyph.ymin);
                Vertices[v + 3] = new Vertex(xmax, ymax, backgroundColor, glyph.xmax, glyph.ymax);
                
                xadv += glyph.xadvance * ScaleFactor + characterSpacing;
            }
            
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
            
            // Position
            GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, stride, 0);
            GL.EnableVertexAttribArray(0);

            // Color
            GL.VertexAttribPointer(1, 4, VertexAttribPointerType.Float, false, stride, 2 * sizeof(float));
            GL.EnableVertexAttribArray(1);

            // UV0
            GL.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, stride, 6 * sizeof(float));
            GL.EnableVertexAttribArray(2);

            hasGeometry = true;
        }
    }
}