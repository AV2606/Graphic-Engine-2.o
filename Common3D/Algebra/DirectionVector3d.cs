using System;
using System.Collections.Generic;
using System.Text;

namespace Common3D.Algebra
{
    public struct DirectionVector3d : IVector
    {
        public readonly static DirectionVector3d Ahead = new DirectionVector3d(new Point3d(1, 1, 1)).Normalize();

        public Point3d PointVector { get; set; }
        public Point3d Direction { get=> PointVector; }

        public DirectionVector3d(Point3d direction)
        {
            PointVector = direction;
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
