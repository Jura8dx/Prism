using System;
using System.IO;
using Prism.UI.Resources;

namespace Prism.UI.Graphics.Text
{
    public class BitmapFont : IFont
    {
        public FontAtlas Texture { get; }
        
        public BitmapGlyph[] Glyphs { get; }
        
        public ushort OriginalFontSize { get; }

        bool disposedValue = false;
        
        public BitmapFont(string dir, string name)
        {
            Texture = FontAtlas.Load(dir, $"{name}.png");
            ResourceStore.textures.Add(name, Texture);
            
            Glyphs = new BitmapGlyph[128];
            
            string font = Path.Combine(dir, $"{name}.fnt");
            
            string[] fontData = File.ReadAllLines(font);
            
            for(int i = 0; i < fontData.Length; i++)
            {
                string[] entries = fontData[i].Split(' ', StringSplitOptions.TrimEntries);
                string tag = entries[0];
                
                if(tag == "info")
                {
                    OriginalFontSize = ushort.Parse(entries[1].Split('=')[1]);
                    continue;
                }
                
                if(tag == "char")
                {
                    BitmapGlyph glyph = new();
                    int index = -1, x = 0, y = 0;
                    
                    for(int j = 1; j < entries.Length; j++)
                    {
                        string[] s = entries[j].Split('=');
                        
                        string attr_name = s[0];
                        short attr_value = short.Parse(s[1]);
                        
                        switch (attr_name)
                        {
                            case "id": index = attr_value; break;
                            case "x": x = attr_value; break;
                            case "y": y = attr_value; break;
                            case "width": glyph.width = attr_value; break;
                            case "height": glyph.height = attr_value; break;
                            case "xoffset": glyph.xoffset = attr_value; break;
                            case "yoffset": glyph.yoffset = attr_value; break;
                            case "xadvance": glyph.xadvance = attr_value; break;
                        }
                    }
                    
                    if (index != -1)
                    {
                        glyph.xmin = x / (float)Texture.Width;
                        glyph.xmax = (x + glyph.width) / Texture.Width;

                        glyph.ymin = (Texture.Height - y - glyph.height) / Texture.Height;
                        glyph.ymax = (Texture.Height - y) / (float)Texture.Height;

                        Glyphs[index] = glyph;
                    }
                }
            }
        }
        
        public void Dispose()
        {
            if(disposedValue)
                return;

            Texture.Dispose();
            disposedValue = true;
            
            GC.SuppressFinalize(this);
        }
        
        ~BitmapFont()
        {
            if (!disposedValue)
            {
                Console.WriteLine($"({nameof(BitmapFont)}) Memory leak detected! Did you forget to call Dispose()?");
            }
        }
    }
}