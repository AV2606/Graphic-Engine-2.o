using System;
using System.Collections.Generic;
using System.Text;

namespace Common3D.Algebra
{
    public class Vector : IVector
    {
        public Point3d PointVector { get; set; }

        public Vector() { }

        public Vector(Point3d point3D)
        {
            this.PointVector = point3D;
        }

        public static Vector operator +(Vector a, IVector b)
        {
            return VectorExtensions.Add(a, b);
        }

        public static Vector operator -(Vector a, IVector b)
        {
            return VectorExtensions.Subtract(a, b);
        }

        public static Vector operator *(Vector a, double scalar)
        {
            return VectorExtensions.Multiply(a, scalar);
        }


    }

    public static class VectorExtensions
    {
        public static DirectionVector3d Normalize<T>(this T vector) where T : IVector
        {
            double length = Math.Sqrt(vector.PointVector.X * vector.PointVector.X + vector.PointVector.Y * vector.PointVector.Y + vector.PointVector.Z * vector.PointVector.Z);
            if (length == 0)
                throw new InvalidOperationException("Cannot normalize a zero-length vector.");
            return new DirectionVector3d(new Point3d(vector.PointVector.X / length, vector.PointVector.Y / length, vector.PointVector.Z / length));
        }

        public static double Length<T>(this T vector) where T : IVector
        {
            return Math.Sqrt(vector.PointVector.X * vector.PointVector.X + vector.PointVector.Y * vector.PointVector.Y + vector.PointVector.Z * vector.PointVector.Z);
        }

        internal static T Add<T,U>(T vector1, U vector2) where T : IVector, new() where U : IVector
        {
            var r= new T();
            r.PointVector = new Point3d(vector1.PointVector.X + vector2.PointVector.X, vector1.PointVector.Y + vector2.PointVector.Y, vector1.PointVector.Z + vector2.PointVector.Z);
            return r;
        }

        public static T Subtract<T,U>(T vector1, U vector2) where T : IVector, new() where U : IVector
        {
            var r = new T();
            r.PointVector = new Point3d(vector1.PointVector.X - vector2.PointVector.X, vector1.PointVector.Y - vector2.PointVector.Y, vector1.PointVector.Z - vector2.PointVector.Z);
            return r;
        }

        public static T Multiply<T>(T vector, double scalar) where T : IVector, new()
        {
            var r = new T();
            r.PointVector = new Point3d(vector.PointVector.X * scalar, vector.PointVector.Y * scalar, vector.PointVector.Z * scalar);
            return r;
        }

    }


}
