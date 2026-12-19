using System;
using Prism.UI.Graphics;
using Prism.UI.Mathematics;
using Prism.UI.Rendering;
using OpenTK.Mathematics;

namespace Prism.UI
{
    public abstract class Application : Node
    {
        public string Name { get; }
        
        public Application(string name)
        {
            Name = name;
        }
        
        /// <summary>
        /// Use this method to generate your application's resources.
        /// </summary>
        public virtual void CreateResources() { }

        /// <summary>
        /// Invoked when this application starts.
        /// </summary>
        public virtual void OnApplicationLoad() { }

        /// <summary>
        /// Invoked once per frame, before the render loop.
        /// </summary>
        public virtual void OnUpdateFrame() { }
    }
}
