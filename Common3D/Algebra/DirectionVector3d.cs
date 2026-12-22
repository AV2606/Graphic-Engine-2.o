using System;
using System.Collections.Generic;
using System.Text;

namespace Common3D.Algebra
{
    public struct DirectionVector3d : IVector
    {
        public Point3d pointVector { get; internal set; }
        public Point3d Direction { get=> pointVector; }

        public DirectionVector3d(Point3d direction)
        {
            pointVector = direction;
        }
        public static DirectionVector3d operator +(DirectionVector3d a, IVector b)
        {
            return VectorExtensions.Add(a, b);
        }

        public static DirectionVector3d operator -(DirectionVector3d a, IVector b)
        {
            return VectorExtensions.Subtract(a, b);
        }

        public static DirectionVector3d operator *(DirectionVector3d a, double scalar)
        {
            return VectorExtensions.Multiply(a, scalar);
        }
    }
}
