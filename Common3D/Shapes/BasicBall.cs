using System;
using System.Collections.Generic;
using System.Text;

namespace Common3D.Shapes
{
    public class BasicBall: IShape
    {
        public double Radius { get; }
        public BasicBall(double radius)
        {
            Radius = radius;
        }

    }
}
