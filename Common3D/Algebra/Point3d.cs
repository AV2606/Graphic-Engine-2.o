using System;
using System.Collections.Generic;
using System.Text;

namespace Common3D.Algebra
{
    public struct Point3d
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public Point3d(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public double Dot(Point3d b)
        {
            return this.X * b.X + this.Y * b.Y + this.Z * b.Z;
        }

        public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);

        public static Point3d operator +(Point3d a, Point3d b)
        {
            return new Point3d(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }
        public static Point3d operator -(Point3d a, Point3d b)
        {
            return new Point3d(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        public static Point3d operator *(Point3d a, double scalar)
        {
            return new Point3d(a.X * scalar, a.Y * scalar, a.Z * scalar);
        }
        
        public static Point3d operator *(double scalar, Point3d a)
        {
            return new Point3d(a.X * scalar, a.Y * scalar, a.Z * scalar);
        }
    }
}
