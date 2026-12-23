using System;
using System.IO;
using OpenTK.Mathematics;
using Prism.UI;
using Prism.UI.Graphics.Text;
using Prism.UI.Graphics;
using Prism.UI.Resources;
using Prism.UI.Graphics.Layout;

namespace SampleUI
{
    internal class SampleApplication() : Application(@"very important program")
    {
        public override void OnApplicationLoad()
        {
            needsGeometry = true;
            backgroundColor = new(0.09f, 0.09f, 0.09f, 1f);
            
            Children = new()
            {
                new LayoutContainer(LayoutDirection.Horizontal)
                {
                    Size = (1f, 30f),
                    relativeSizeAxes = Axes.X,
                    
                    Children = new()
                    {
                        new Node()
                        {
                            needsGeometry = true,
                            backgroundColor = new(.15f, .15f, .15f, 1f),
                            Size = (50f, 1f),
                            relativeSizeAxes = Axes.Y,
                            margin = (2f, 1f, 2f, 1f),
                            
                            Children = new()
                            {
                                new TextNode("File", ResourceStore.fonts["torus"], 12f)
                                {
                                    Size = (1f, 1f),
                                    relativeSizeAxes = Axes.Both,
                                    textAlignment = Anchor.MiddleCenter,
                                }
                            }
                        },
                        new Node()
                        {
                            needsGeometry = true,
                            backgroundColor = new(.15f, .15f, .15f, 1f),
                            Size = (50f, 1f),
                            relativeSizeAxes = Axes.Y,
                            margin = (2f, 1f, 2f, 1f),

                            Children = new()
                            {
                                new TextNode("Edit", ResourceStore.fonts["torus"], 12f)
                                {
                                    Size = (1f, 1f),
                                    relativeSizeAxes = Axes.Both,
                                    textAlignment = Anchor.MiddleCenter,
                                }
                            }
                        },
                        new Node()
                        {
                            needsGeometry = true,
                            backgroundColor = new(.15f, .15f, .15f, 1f),
                            Size = (70f, 1f),
                            relativeSizeAxes = Axes.Y,
                            margin = (2f, 1f, 2f, 1f),

                            Children = new()
                            {
                                new TextNode("Object", ResourceStore.fonts["torus"], 12f)
                                {
                                    Size = (1f, 1f),
                                    relativeSizeAxes = Axes.Both,
                                    textAlignment = Anchor.MiddleCenter,
                                }
                            }
                        },
                    }
                }
            };
        }
        
        public override void CreateResources()
        {
            string fontDir = Path.Combine(AppContext.BaseDirectory, @"Datafiles/Fonts");
            ResourceStore.fonts.Add("torus", new BitmapFont(fontDir, "torus-reg"));
        }
    }
}
