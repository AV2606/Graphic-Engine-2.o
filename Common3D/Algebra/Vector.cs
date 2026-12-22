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
            double length = Math.Sqrt(vector.pointVector.X * vector.pointVector.X + vector.pointVector.Y * vector.pointVector.Y + vector.pointVector.Z * vector.pointVector.Z);
            if (length == 0)
                throw new InvalidOperationException("Cannot normalize a zero-length vector.");
            return new DirectionVector3d(new Point3d(vector.pointVector.X / length, vector.pointVector.Y / length, vector.pointVector.Z / length));
        }

        public static double Length<T>(this T vector) where T : IVector
        {
            return Math.Sqrt(vector.pointVector.X * vector.pointVector.X + vector.pointVector.Y * vector.pointVector.Y + vector.pointVector.Z * vector.pointVector.Z);
        }

        internal static T Add<T,U>(T vector1, U vector2) where T : IVector, new() where U : IVector
        {
            var r= new T();
            r.pointVector = new Point3d(vector1.pointVector.X + vector2.pointVector.X, vector1.pointVector.Y + vector2.pointVector.Y, vector1.pointVector.Z + vector2.pointVector.Z);
            return r;
        }

        public static T Subtract<T,U>(T vector1, U vector2) where T : IVector, new() where U : IVector
        {
            var r = new T();
            r.pointVector = new Point3d(vector1.pointVector.X - vector2.pointVector.X, vector1.pointVector.Y - vector2.pointVector.Y, vector1.pointVector.Z - vector2.pointVector.Z);
            return r;
        }

        public static T Multiply<T>(T vector, double scalar) where T : IVector, new()
        {
            var r = new T();
            r.pointVector = new Point3d(vector.pointVector.X * scalar, vector.pointVector.Y * scalar, vector.pointVector.Z * scalar);
            return r;
        }

    }


}
