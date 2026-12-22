using Common3D.Algebra;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraphicStage.ViewItems
{
    public class Ray
    {
        public DirectionVector3d Direction { get; set; }
        public Point3d Origin { get; set; }

        public Ray(DirectionVector3d normalizedDirection, Point3d origin)
        {
            Direction = normalizedDirection;
            Origin = origin;
        }

        public static Ray FromPoints(Point3d origin, Point3d target)
        {
            DirectionVector3d direction = new DirectionVector3d(target - origin).Normalize();
            return new Ray(direction, origin);
        }

    }
}
