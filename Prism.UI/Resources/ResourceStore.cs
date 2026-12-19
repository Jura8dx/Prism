using System;
using System.IO;
using System.Collections.Generic;
using Prism.UI.Graphics;

namespace Prism.UI.Resources
{
    public static class ResourceStore
    {
        public static readonly Dictionary<string, Shader> shaders = [];
        
        public static readonly Dictionary<string, Texture2D> textures = [];
        
        public static void GenerateDefaultResources()
        {
            string shaderDir = Path.Combine(AppContext.BaseDirectory, @"Datafiles/Shaders");
            string textureDir = Path.Combine(AppContext.BaseDirectory, @"Datafiles/Textures");

            shaders.Add("ui-default", Shader.Load(shaderDir, "ui-default"));
            textures.Add("white-pixel", Texture2D.Load(textureDir, "white-pixel.png"));
        }
    }
}
