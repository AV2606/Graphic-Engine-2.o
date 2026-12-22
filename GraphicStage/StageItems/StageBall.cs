using Common2D.ColorScheme;
using Common3D.Algebra;
using Common3D.Shapes;
using GraphicStage.TexturesItems;
using GraphicStage.ViewItems;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraphicStage.StageItems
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

        public BGRA Color { get; set; } = new BGRA(255,0,0,255);

        /// <summary>
        /// Intersects the ray with the ball. Returns an empty span on a miss,
        /// or a single shaded color for the nearest hit in front of the ray origin.
        /// </summary>
        public Span<(Point3d,BGRA)> Intersect(Ray ray)
        {
            Point3d d = ray.Direction.Direction;
            Point3d oc = ray.Origin - Position;

            // Solve |oc + t*d|^2 = r^2  (d is normalized, so a = 1)
            double b = oc.Dot(d);
            double c = oc.Dot(oc) - Radius * Radius;
            double discriminant = b * b - c;
            if (discriminant < 0)
                return Span<(Point3d,BGRA)>.Empty;

            double sqrt = Math.Sqrt(discriminant);
            double t = -b - sqrt;       // nearest hit
            if (t < 0)
                t = -b + sqrt;          // origin inside the ball: use the far hit
            if (t < 0)
                return Span<(Point3d,BGRA)>.Empty; // ball is behind the ray

            Point3d hit = ray.Origin + d * t;
            Point3d normal = (hit - Position) * (1.0 / Radius);

            // Simple headlight shading: brighter where the surface faces the ray origin.
            double light = Math.Max(0, -normal.Dot(d));
            return new[] { (hit, Shade(Color, light)) };
        }

        private static BGRA Shade(BGRA color, double factor)
        {
            var (b, g, r, a) = color.ToBGRABytesTuple();
            return new BGRA((byte)(b * factor), (byte)(g * factor), (byte)(r * factor), a);
        }

    }
}
