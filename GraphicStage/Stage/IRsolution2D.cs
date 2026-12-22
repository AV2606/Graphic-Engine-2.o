using System;
using System.Collections.Generic;
using System.Text;

namespace GraphicStage.Stage
{
    public struct Resolution2D
    {
        public double Width { get; }

        public double Height { get; }

        public Resolution2D(double width, double height)
        {
            Width = width;
            Height = height;
        }
    }
}
