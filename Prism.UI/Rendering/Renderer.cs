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
            
            Layout.LayoutNode(application);
            
            ResourceStore.textures["white-pixel"].Use(TextureUnit.Texture0);
            Shader shader = ResourceStore.shaders["ui-default"];
            shader.Use();
            
            GL.UniformMatrix4(shader["ViewportProj"], false, ref currentViewportProjection);
            
            RenderNodeRecursive(application);
        }
        
        private static void RenderNodeRecursive(Node node)
        {
            if(node.needsGeometry)
            {
                GL.BindVertexArray(node.vertexArrayObject);
                GL.DrawElements(PrimitiveType.Triangles, 6, DrawElementsType.UnsignedInt, 0);
            }
            
            foreach(Node child in node)
                RenderNodeRecursive(child);
        }
    }
}
