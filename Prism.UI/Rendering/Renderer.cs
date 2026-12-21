using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Prism.UI.Graphics;
using Prism.UI.Graphics.Layout;
using Prism.UI.Resources;
using Prism.UI.Extensions;
using System.Linq;

namespace Prism.UI.Rendering
{
    public static class Renderer
    {
        private static Matrix4 currentViewportProjection;
        
        private static Texture2D? activeTexture;
        
        private static Shader? activeShader;
        
        internal static void RenderFrame(Application application, Vector2i viewportSize)
        {
            Matrix4.CreateOrthographicOffCenter(0f, viewportSize.X, viewportSize.Y, 0f, -1f, 1f, out currentViewportProjection);
            
            application.LayoutPosition = Vector2.Zero;
            application.LayoutSize = viewportSize;
            
            LayoutNode(application);
            
            RenderNodeRecursive(application);
        }
        
        private static void RenderNodeRecursive(Node node)
        {
            if(node.needsGeometry)
            {
                node.texture ??= ResourceStore.textures["white-pixel"];
                node.shader ??= ResourceStore.shaders["ui-default"];
                
                if(!ReferenceEquals(node.texture, activeTexture))
                {
                    activeTexture = node.texture;
                    activeTexture.Use(TextureUnit.Texture0);
                }
                
                if(!ReferenceEquals(node.shader, activeShader))
                {
                    activeShader = node.shader;
                    activeShader.Use();
                    
                    GL.UniformMatrix4(activeShader["ViewportProj"], false, ref currentViewportProjection);
                }
                
                GL.BindVertexArray(node.VertexArrayObject);
                GL.DrawElements(PrimitiveType.Triangles, node.Indices.Length, DrawElementsType.UnsignedInt, 0);
            }
            
            foreach(Node child in node)
                RenderNodeRecursive(child);
            
            activeTexture = null;
            activeShader = null;
        }
        
        public static void LayoutNode(Node node)
        {
            if (node.Parent != null)
            {
                float paddedSizeX = node.Parent.LayoutSize.X - node.Parent.padding.W - node.Parent.padding.Y;
                float paddedSizeY = node.Parent.LayoutSize.Y - node.Parent.padding.X - node.Parent.padding.Z;
                
                float paddedAnchorX = node.Parent.LayoutPosition.X + node.Parent.padding.W;
                float paddedAnchorY = node.Parent.LayoutPosition.Y + node.Parent.padding.X;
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
                
                Vector2 marginSize = (size.X - node.margin.Y - node.margin.W, size.Y - node.margin.X - node.margin.Z);
                Vector2 marginPosition = (paddedAnchorPosition.X + node.margin.W, paddedAnchorPosition.Y + node.margin.X);
                
                node.LayoutSize = marginSize;
                node.LayoutPosition = marginPosition + anchorOffset + node.Position + originOffset;
            }
            
            (node as ILayoutNode)?.LayoutChildren();
            
            if (node.needsGeometry)
                node.UpdateGeometry();
            
            foreach (Node child in node)
                LayoutNode(child);
        }
    }
}
