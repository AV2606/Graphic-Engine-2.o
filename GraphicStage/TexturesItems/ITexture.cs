using Common2D.ColorScheme;
using GraphicStage.ViewItems;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraphicStage.TexturesItems
{
    public interface ITexture
    {
        public Span<BGRA> Intersect(Ray ray);
    }
}
