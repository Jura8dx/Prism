using System;
using System.Runtime.CompilerServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Prism.UI.Graphics.Layout;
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
            
            float xadv = 0f;
            for(int i = 0, v = 0; i < Text.Length; i++, v += 4)
            {
                BitmapGlyph glyph = Font.Glyphs[Text[i]];
                
                if(glyph == null) continue;
                
                float xoffset = glyph.xoffset * ScaleFactor;
                float yoffset = glyph.yoffset * ScaleFactor;
                
                float xmin = LayoutPosition.X + xadv + xoffset;
                float xmax = LayoutPosition.X + xadv + glyph.width * ScaleFactor + xoffset;
                
                float ymin = LayoutPosition.Y + glyph.height * ScaleFactor + yoffset;
                float ymax = LayoutPosition.Y + yoffset;
                
                Vertices[v + 0] = new Vertex(xmin, ymax, backgroundColor, glyph.xmin, glyph.ymax);
                Vertices[v + 1] = new Vertex(xmin, ymin, backgroundColor, glyph.xmin, glyph.ymin);
                Vertices[v + 2] = new Vertex(xmax, ymin, backgroundColor, glyph.xmax, glyph.ymin);
                Vertices[v + 3] = new Vertex(xmax, ymax, backgroundColor, glyph.xmax, glyph.ymax);
                
                xadv += glyph.xadvance * ScaleFactor + characterSpacing;
            }
            
            width = xadv;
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