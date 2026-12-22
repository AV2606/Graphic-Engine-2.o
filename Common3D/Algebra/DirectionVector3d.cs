using System;
using System.Collections.Generic;
using System.Text;

namespace Common3D.Algebra
{
    public struct DirectionVector3d : IVector
    {
        public Point3d pointVector { get; }
        public Point3d Direction { get=> pointVector; }

        public DirectionVector3d(Point3d direction)
        {
            pointVector = direction;
        }

        public double Length() => VectorExtensions.Length(this);
    }
}
