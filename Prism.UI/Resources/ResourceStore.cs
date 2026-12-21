using System;
using System.IO;
using System.Collections.Generic;
using Prism.UI.Graphics;
using Prism.UI.Graphics.Text;

namespace Prism.UI.Resources
{
    public static class ResourceStore
    {
        public static readonly Dictionary<string, Shader> shaders = [];
        
        public static readonly Dictionary<string, Texture2D> textures = [];
        
        public static readonly Dictionary<string, BitmapFont> fonts = [];
        
        public static void GenerateDefaultResources()
        {
            string shaderDir = Path.Combine(AppContext.BaseDirectory, @"Datafiles/Shaders");
            shaders.Add("ui-default", Shader.Load(shaderDir, "ui-default"));
            shaders.Add("ui-text", Shader.Load(shaderDir, "ui-text"));
            
            string textureDir = Path.Combine(AppContext.BaseDirectory, @"Datafiles/Textures");
            textures.Add("white-pixel", Texture2D.Load(textureDir, "white-pixel.png"));
        }
    }
}
