using Common2D.ColorScheme;
using Common3D.Algebra;
using GraphicStage.StageItems;
using GraphicStage.ViewItems;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraphicStage.TexturesItems
{
    public interface ITexture : IStageItem
    {
        public Span<(Point3d,BGRA)> Intersect(Ray ray);
    }
}
