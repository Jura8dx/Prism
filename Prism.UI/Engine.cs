#nullable disable

using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using Prism.UI.Rendering;
using Prism.UI.Resources;

namespace Prism.UI
{
    public static class Engine
    {
        /// <summary>
        /// Window that the application will be rendered in.
        /// </summary>
        public static NativeWindow Window { get; private set; }
        
        /// <summary>
        /// Application that will be ran by the engine.
        /// </summary>
        public static Application Application { get; private set; }
        
        public static void Run(Application application)
        {
            Application = application;
            Window = new NativeWindow(new NativeWindowSettings()
            {
                Title = Application.Name,
                ClientSize = (1200, 800),
                Vsync = VSyncMode.On
            });

            Window.Resize += OnWindowResize;
            Window.MakeCurrent();

            GL.Viewport(0, 0, Window.ClientSize.X, Window.ClientSize.Y);
            GL.ClearColor(0f, 0f, 0f, 1f);
            
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
            GL.Disable(EnableCap.DepthTest);
            
            ResourceStore.GenerateDefaultResources();
            
            Application.CreateResources();
            Application.OnApplicationLoad();

            while (!Window.IsExiting)
            {
                Window.ProcessEvents(0.0);
                if (Window.IsExiting)
                    break;

                Application.OnUpdateFrame();

                GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
                Renderer.RenderFrame(Application, Window.ClientSize);
                Window.Context.SwapBuffers();
            }

            Window.Resize -= OnWindowResize;
            Window.Dispose();
        }
        
        private static void OnWindowResize(ResizeEventArgs e)
        {
            GL.Viewport(0, 0, e.Width, e.Height);
        }
    }
}
