using Common2D.ColorScheme;
using Common3D.Algebra;
using Common3D.Shapes;
using Common3D.StageItems;
using GraphicStage.TexturesItems;
using GraphicStage.ViewItems;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common3D.StageItems
{
    public class StageBall : BasicBall, IStageItem, ITexture
    {
        public Point3d Position { get; set; }
        public DirectionVector3d Direction { get; set; }
        public StageBall(double radius, Point3d position, DirectionVector3d direction) : base(radius)
        {
            Position = position;
            Direction = direction;
        }

        public Span<BGRA> Intersect(Ray ray)
        {
        }

    }
}
