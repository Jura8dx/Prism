using OpenTK.Mathematics;
using Prism.UI;
using Prism.UI.Graphics;
using Prism.UI.Graphics.Nodes;

namespace SampleUI
{
    internal class SampleApplication : Application
    {
        public SampleApplication() : base(@"very important program")
        {
            Children =
            [
                new TexturedNode()
                {
                    backgroundColor = Color4.White,
                    size = (1f, 1f),
                    relativeSizeAxes = Axes.Both,
                    anchor = Anchor.MiddleCenter,
                    origin = Anchor.MiddleCenter,
                    
                    Children =
                    [
                        new TexturedNode()
                        {
                            backgroundColor = Color4.Red,
                            size = (20f, 1f),
                            relativeSizeAxes = Axes.Y,
                            origin = Anchor.MiddleLeft,
                            anchor = Anchor.MiddleLeft,
                        },
                        new TexturedNode()
                        {
                            backgroundColor = Color4.Blue,
                            size = (20f, 1f),
                            relativeSizeAxes = Axes.Y,
                            origin = Anchor.MiddleRight,
                            anchor = Anchor.MiddleRight,
                        }
                    ]
                },
            ];
        }
    }
}
