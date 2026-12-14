using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentTimeManagement.Forms.UI
{
    /// <summary>
    /// Small, dependency free drawing helpers shared by the custom drawn controls.
    /// </summary>
    internal static class UiDrawing
    {
        /// <summary>
        /// Builds a closed <see cref="GraphicsPath"/> describing a rectangle with rounded corners.
        /// The caller owns the returned path and must dispose it.
        /// </summary>
        internal static GraphicsPath RoundedRectangle(Rectangle bounds, int cornerRadius)
        {
            GraphicsPath path = new GraphicsPath();

            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return path;
            }

            if (cornerRadius <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            int diameter = cornerRadius * 2;
            if (diameter > bounds.Width)
            {
                diameter = bounds.Width;
            }

            if (diameter > bounds.Height)
            {
                diameter = bounds.Height;
            }

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}
