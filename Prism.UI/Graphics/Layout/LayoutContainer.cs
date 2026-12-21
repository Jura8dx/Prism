using System;

namespace Prism.UI.Graphics.Layout
{
    public class LayoutContainer(LayoutDirection direction) : Node, ILayoutNode
    {
        public LayoutDirection direction = direction;
        
        public bool reverseDirection = false;
        
        public float spaceBetween;
        
        public void LayoutChildren()
        {
            Anchor targetAnchor = reverseDirection ? Anchor.BottomRight : Anchor.TopLeft;
            
            float cursor = 0f;
            for (int i = 0; i < ChildCount; i++)
            {
                this[i].anchor = targetAnchor;
                this[i].origin = targetAnchor;
                this[i].relativeSizeAxes = direction == LayoutDirection.Horizontal ? Axes.Y : Axes.X;
                
                if(direction == LayoutDirection.Horizontal)
                    this[i].height = 1f;
                else 
                    this[i].width = 1f;
                
                this[i].Position = (direction == LayoutDirection.Horizontal ? cursor : 0f, direction == LayoutDirection.Vertical ? cursor : 0f);
                cursor += (direction == LayoutDirection.Horizontal ? this[i].width : this[i].height) * (reverseDirection ? -1f : 1f);
            }
        }
    }
    
    public enum LayoutDirection
    {
        Vertical,
        Horizontal
    }
}
