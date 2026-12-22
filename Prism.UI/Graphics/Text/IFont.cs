using System;

namespace Prism.UI.Graphics.Text
{
    public interface IFont : IDisposable
    {
        public FontAtlas Texture { get; }

        public BitmapGlyph[] Glyphs { get; }
        
        public ushort OriginalFontSize { get; }
    }
}