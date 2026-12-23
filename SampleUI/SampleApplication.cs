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
            backgroundColor = new(0.09f, 0.09f, 0.09f, 1f);
            padding = (20f, 20f, 20f, 20f);
            
            Children = new()
            {
                new Node()
                {
                    backgroundColor = new(0.19f, 0.19f, 0.19f, 1f),
                    Size = (1f, 1f),
                    needsGeometry = true,
                    origin = Anchor.MiddleCenter,
                    anchor = Anchor.MiddleCenter,
                    relativeSizeAxes = Axes.Both,
                    padding = (20f, 20f, 20f, 20f),
                    
                    Children = new()
                    {
                        new TextNode("top-left", ResourceStore.fonts["torus"], 20f)
                        {
                            textAlignment = Anchor.TopLeft,
                            backgroundColor = Color4.White,
                            Size = (1f, 1f),
                            relativeSizeAxes = Axes.Both
                        },
                        new TextNode("top-center", ResourceStore.fonts["torus"], 20f)
                        {
                            textAlignment = Anchor.TopCenter,
                            backgroundColor = Color4.White,
                            Size = (1f, 1f),
                            relativeSizeAxes = Axes.Both
                        },
                        new TextNode("top-right", ResourceStore.fonts["torus"], 20f)
                        {
                            textAlignment = Anchor.TopRight,
                            backgroundColor = Color4.White,
                            Size = (1f, 1f),
                            relativeSizeAxes = Axes.Both
                        },
                        
                        new TextNode("middle-left", ResourceStore.fonts["torus"], 20f)
                        {
                            textAlignment = Anchor.MiddleLeft,
                            backgroundColor = Color4.White,
                            Size = (1f, 1f),
                            relativeSizeAxes = Axes.Both
                        },
                        new TextNode("middle-center", ResourceStore.fonts["torus"], 20f)
                        {
                            textAlignment = Anchor.MiddleCenter,
                            backgroundColor = Color4.White,
                            Size = (1f, 1f),
                            relativeSizeAxes = Axes.Both
                        },
                        new TextNode("middle-right", ResourceStore.fonts["torus"], 20f)
                        {
                            textAlignment = Anchor.MiddleRight,
                            backgroundColor = Color4.White,
                            Size = (1f, 1f),
                            relativeSizeAxes = Axes.Both
                        },

                        new TextNode("bottom-left", ResourceStore.fonts["torus"], 20f)
                        {
                            textAlignment = Anchor.BottomLeft,
                            backgroundColor = Color4.White,
                            Size = (1f, 1f),
                            relativeSizeAxes = Axes.Both
                        },
                        new TextNode("bottom-center", ResourceStore.fonts["torus"], 20f)
                        {
                            textAlignment = Anchor.BottomCenter,
                            backgroundColor = Color4.White,
                            Size = (1f, 1f),
                            relativeSizeAxes = Axes.Both
                        },
                        new TextNode("bottom-right", ResourceStore.fonts["torus"], 20f)
                        {
                            textAlignment = Anchor.BottomRight,
                            backgroundColor = Color4.White,
                            Size = (1f, 1f),
                            relativeSizeAxes = Axes.Both
                        },
                    }
                }
            };
        }
        
        public override void CreateResources()
        {
            string fontDir = Path.Combine(AppContext.BaseDirectory, @"Datafiles/Fonts");
            ResourceStore.fonts.Add("torus", new BitmapFont(fontDir, "torus-reg_bm"));
            ResourceStore.fonts.Add("cascadia", new BitmapFont(fontDir, "cascadiacode-reg_bm"));
        }
    }
}
