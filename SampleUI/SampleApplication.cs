using System;
using System.IO;
using OpenTK.Mathematics;
using Prism.UI;
using Prism.UI.Graphics.Text;
using Prism.UI.Graphics;
using Prism.UI.Resources;

namespace SampleUI
{
    internal class SampleApplication() : Application(@"very important program")
    {
        public override void OnApplicationLoad()
        {
            // needsGeometry = true;
            backgroundColor = new(0.18f, 0.19f, 0.25f, 1f);
            
            Add(new TextNode("public override void OnApplicationLoad()", ResourceStore.fonts["cascadia-reg"], 40f)
            {
                backgroundColor = Color4.White,
                y = -50f,
                origin = Anchor.MiddleCenter,
                anchor = Anchor.MiddleCenter,
            });

            Add(new TextNode("this is my favorite font!!", ResourceStore.fonts["torus-reg"], 40f)
            {
                backgroundColor = Color4.Green,
                y = 50f,
                origin = Anchor.MiddleCenter,
                anchor = Anchor.MiddleCenter,
            });
        }
        
        public override void CreateResources()
        {
            string fontDir = Path.Combine(AppContext.BaseDirectory, @"Datafiles/Fonts");
            ResourceStore.fonts.Add("torus-reg", new BitmapFont(fontDir, "torus-reg_bm", 72f));
            ResourceStore.fonts.Add("cascadia-reg", new BitmapFont(fontDir, "cascadia-reg_bm", 72f));
        }
    }
}
