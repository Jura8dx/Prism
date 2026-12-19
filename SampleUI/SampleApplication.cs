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
                },
                new TexturedNode()
                {
                    backgroundColor = Color4.Red,
                    size = (1f, 1f),
                    relativeSizeAxes = Axes.Both,
                    margin = (20f, 20f, 20f, 20f),
                }
            ];
        }
    }
}
