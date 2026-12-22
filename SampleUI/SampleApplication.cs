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

            Add(new TextNode(@"what if fred", ResourceStore.fonts["torus"], 30f)
            {
                y = -50f,
                backgroundColor = Color4.White,
                origin = Anchor.MiddleCenter,
                anchor = Anchor.MiddleCenter,
            });

            Add(new TextNode(@"or or or or or", ResourceStore.fonts["torus"], 30f)
            {
                y = 50f,
                backgroundColor = Color4.White,
                origin = Anchor.MiddleCenter,
                anchor = Anchor.MiddleCenter,
            });
        }
        
        public override void CreateResources()
        {
            string fontDir = Path.Combine(AppContext.BaseDirectory, @"Datafiles/Fonts");
            ResourceStore.fonts.Add("torus", new BitmapFont(fontDir, "torus-reg_bm"));
            ResourceStore.fonts.Add("cascadia", new BitmapFont(fontDir, "cascadiacode-reg_bm"));
        }
    }
}
