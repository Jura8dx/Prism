using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Prism.UI.Graphics;
using Prism.UI.Resources;
using Prism.UI.Extensions;
using Prism.UI.Graphics.Nodes;

namespace Prism.UI.Rendering
{
    public static class Renderer
    {
        private static Matrix4 currentViewportProjection;
        
        internal static void RenderFrame(Application application, Vector2i viewportSize)
        {
            Matrix4.CreateOrthographicOffCenter(0f, viewportSize.X, viewportSize.Y, 0f, -1f, 1f, out currentViewportProjection);
            
            application.layoutPosition = Vector2.Zero;
            application.layoutSize = viewportSize;
            
            UpdateNodeRecursive(application);
            
            ResourceStore.textures["white-pixel"].Use(TextureUnit.Texture0);
            Shader shader = ResourceStore.shaders["ui-default"];
            shader.Use();
            
            GL.UniformMatrix4(shader["ViewportProj"], false, ref currentViewportProjection);
            
            RenderNodeRecursive(application);
        }

        private static void UpdateNodeRecursive(Node node)
        {
            if (node.Parent != null)
            {
                float paddedSizeX = node.Parent.layoutSize.X - node.Parent.padding.W - node.Parent.padding.Y - node.margin.W - node.margin.Y;
                float paddedSizeY = node.Parent.layoutSize.Y - node.Parent.padding.X - node.Parent.padding.Z - node.margin.X - node.margin.Z;
                
                float paddedAnchorX = node.Parent.layoutPosition.X + node.Parent.padding.W + node.margin.W;
                float paddedAnchorY = node.Parent.layoutPosition.Y + node.Parent.padding.X + node.margin.X;
                Vector2 paddedAnchorPosition = (paddedAnchorX, paddedAnchorY);
                
                float width = node.relativeSizeAxes.HasFlagFast(Axes.X) ? node.width * paddedSizeX : node.width;
                float height = node.relativeSizeAxes.HasFlagFast(Axes.Y) ? node.height * paddedSizeY : node.height;
                Vector2 size = (width, height);
                
                float originOffsetX = node.origin.HasFlagFast(Anchor.x0) ? 0f : (node.origin.HasFlagFast(Anchor.x1) ? -size.X / 2f : -size.X);
                float originOffsetY = node.origin.HasFlagFast(Anchor.y0) ? 0f : (node.origin.HasFlagFast(Anchor.y1) ? -size.Y / 2f : -size.Y);
                Vector2 originOffset = (originOffsetX, originOffsetY);
                
                float anchorOffsetX = node.anchor.HasFlagFast(Anchor.x0) ? 0f : (node.anchor.HasFlagFast(Anchor.x1) ? paddedSizeX / 2f : paddedSizeX);
                float anchorOffsetY = node.anchor.HasFlagFast(Anchor.y0) ? 0f : (node.anchor.HasFlagFast(Anchor.y1) ? paddedSizeY / 2f : paddedSizeY);
                Vector2 anchorOffset = (anchorOffsetX, anchorOffsetY);

                node.layoutSize = size;
                node.layoutPosition = paddedAnchorPosition + anchorOffset + node.position + originOffset;
            }
            
            if (node is TexturedNode t)
                t.UpdateGeometry();
            
            foreach (Node child in node)
                UpdateNodeRecursive(child);
        }
        
        private static void RenderNodeRecursive(Node node)
        {
            if(node is TexturedNode t)
            {
                GL.BindVertexArray(t.VertexArrayObject);
                GL.DrawElements(PrimitiveType.Triangles, 6, DrawElementsType.UnsignedInt, 0);
            }
            
            foreach(Node child in node)
                RenderNodeRecursive(child);
        }
    }
}
