using System;
using System.Collections.Generic;
using System.Text;

namespace Common3D.Algebra
{
    public class Vector : IVector
    {
        public Point3d pointVector { get; set; }

        public Vector() { }

        public Vector(Point3d point3D)
        {
            this.pointVector = point3D;
        }

        public double Length()=> VectorExtensions.Length(this);
    }

    public static class VectorExtensions
    {
        public static DirectionVector3d Normalize(this IVector vector)
        {
            double length = Math.Sqrt(vector.pointVector.X * vector.pointVector.X + vector.pointVector.Y * vector.pointVector.Y + vector.pointVector.Z * vector.pointVector.Z);
            if (length == 0)
                throw new InvalidOperationException("Cannot normalize a zero-length vector.");
            return new DirectionVector3d(new Point3d(vector.pointVector.X / length, vector.pointVector.Y / length, vector.pointVector.Z / length));
        }

        public static double Length(this IVector vector)
        {
            return Math.Sqrt(vector.pointVector.X * vector.pointVector.X + vector.pointVector.Y * vector.pointVector.Y + vector.pointVector.Z * vector.pointVector.Z);
        }
    }


}
