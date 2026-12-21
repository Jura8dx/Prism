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
            needsGeometry = true;
            backgroundColor = new(0.18f, 0.19f, 0.25f, 1f);
            
            Add(new TextNode("I love addison williams", ResourceStore.fonts["torus-reg"], 50f)
            {
                backgroundColor = Color4.White,
                origin = Anchor.MiddleCenter,
                anchor = Anchor.MiddleCenter,
            });
        }
        
        public override void CreateResources()
        {
            string fontDir = Path.Combine(AppContext.BaseDirectory, @"Datafiles/Fonts");
            ResourceStore.fonts.Add("torus-reg", new BitmapFont(fontDir, "torus-reg_bm", 72f));
        }
    }
}
