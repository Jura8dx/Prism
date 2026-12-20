using OpenTK.Mathematics;
using Prism.UI.Extensions;

namespace Prism.UI.Graphics.Nodes
{
    public static class Layout
    {
        public static void LayoutNode(Node node)
        {
            if (node.parent != null)
            {
                float paddedSizeX = node.parent.layoutSize.X - node.parent.padding.W - node.parent.padding.Y;
                float paddedSizeY = node.parent.layoutSize.Y - node.parent.padding.X - node.parent.padding.Z;
                
                float paddedAnchorX = node.parent.layoutPosition.X + node.parent.padding.W;
                float paddedAnchorY = node.parent.layoutPosition.Y + node.parent.padding.X;
                Vector2 paddedAnchorPosition = (paddedAnchorX, paddedAnchorY);
                
                float width = node.relativeSizeAxes.HasFlagFast(Axes.X) ? node.width * paddedSizeX : node.width;
                float height = node.relativeSizeAxes.HasFlagFast(Axes.Y) ? node.height * paddedSizeY : node.height;
                Vector2 size = (width, height);
                
                float originOffsetX = node.origin.HasFlagFast(Anchor.x0) ? 0f : (node.origin.HasFlagFast(Anchor.x1) ? -size.X / 2f : -size.X);
                float originOffsetY = node.origin.HasFlagFast(Anchor.y0) ? 0f : (node.origin.HasFlagFast(Anchor.y1) ? -size.Y / 2f : -size.Y);
                Vector2 originOffset = (originOffsetX, originOffsetY);

                float anchorOffsetX = node.anchor.HasFlagFast(Anchor.x0) ? 0f : (node.anchor.HasFlagFast(Anchor.x1) ? paddedSizeX / 2f : paddedSizeX);
                float anchorOffsetY = node.anchor.HasFlagFast(Anchor.y0) ? 0f : (node.anchor.HasFlagFast(Anchor.y1) ? paddedSizeY / 2f : paddedSizeY);
                Vector2 anchorOffset = (anchorOffsetX, anchorOffsetY);
                
                Vector2 marginSize = (size.X - node.margin.Y - node.margin.W, size.Y - node.margin.X - node.margin.Z);
                Vector2 marginPosition = (paddedAnchorPosition.X + node.margin.W, paddedAnchorPosition.Y + node.margin.X);

                node.layoutSize = marginSize;
                node.layoutPosition = marginPosition + anchorOffset + node.position + originOffset;
            }
            
            (node as ILayoutNode)?.LayoutChildren();
            
            if (node.needsGeometry)
                node.UpdateGeometry();

            foreach (Node child in node)
                LayoutNode(child);
        }
    }
}