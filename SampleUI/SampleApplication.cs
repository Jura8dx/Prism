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
            needsGeometry = true;
            backgroundColor = new(0.18f, 0.19f, 0.25f, 1f);
            
            children =
            [
                new LayoutContainer(LayoutDirection.Horizontal)
                {
                    reverseDirection = true,
                    
                    needsGeometry = true,
                    backgroundColor = new(0.22f, 0.24f, 0.32f, 1f),
                    size = (1f, 1f),
                    relativeSizeAxes = Axes.Both,
                    margin = (25f, 25f, 25f, 25f),
                    
                    children =
                    [
                        new Node()
                        {
                            needsGeometry = true,
                            backgroundColor = new(0.36f, 0.4f, 0.53f, 1f),
                            width = 100f,
                            margin = (10f, 10f, 10f, 10f),
                        },
                        new Node()
                        {
                            needsGeometry = true,
                            backgroundColor = new(0.36f, 0.4f, 0.53f, 1f),
                            width = 200f,
                            margin = (10f, 10f, 10f, 10f),
                        },
                        new Node()
                        {
                            needsGeometry = true,
                            backgroundColor = new(0.36f, 0.4f, 0.53f, 1f),
                            width = 150f,
                            margin = (10f, 10f, 10f, 10f),
                        },
                    ]
                }
            ];
        }
    }
}
