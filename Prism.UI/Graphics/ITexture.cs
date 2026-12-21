using System;

namespace Prism.UI.Graphics
{
    public interface ITexture : IDisposable
    {
        int Width { get; }
        
        int Height { get; }
        
        public void Use();
    }
    
    public interface ITexture<T> : ITexture where T : ITexture<T>
    {
        static abstract T Load(string dir, string name);
    }
}