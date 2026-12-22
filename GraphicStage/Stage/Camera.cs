using Common2D;
using Common2D.ColorScheme;
using Common3D.Algebra;
using GraphicStage.StageItems;
using GraphicStage.ViewItems;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace GraphicStage.Stage
{


    public class Camera:IStageItem
    {

        public Resolution2D Resolution { get; private set; }
        private Point3d _position;
        public Point3d Position { get => _position; set => SetPosition(value); }
        private DirectionVector3d _direction;
        public DirectionVector3d Direction { get => _direction; set => SetDirection(value); }
        public double FieldOfViewXRadians { get; set; } = .67;
        public double FieldOfViewYRadians { get; set; } = .67;
        public double aspectRatio => (double)Resolution.Width / Resolution.Height;


        public Camera(Resolution2D resolution, Point3d position, DirectionVector3d direction) 
        {
            Resolution = resolution;
            Position = position;
            Direction = direction;
        }

        public void SetResolution(Resolution2D resolution)
        {
            Resolution = resolution;
        }

        public void SetPosition(Point3d position)
        {
            _position = position;
        }

        public void SetDirection(DirectionVector3d direction)
        {
            _direction = direction;
        }

        public Ray GetRayForPixel(int pixelX, int pixelY)
        {
            double fovXRad = FieldOfViewXRadians;
            double fovYRad = FieldOfViewYRadians;
            double pixelNDCX = (pixelX + 0.5) / Resolution.Width;
            double pixelNDCY = (pixelY + 0.5) / Resolution.Height;
            double pixelScreenX = 2 * pixelNDCX - 1;
            double pixelScreenY = 1 - 2 * pixelNDCY;
            double pixelCameraX = pixelScreenX * Math.Tan(fovXRad / 2) * aspectRatio;
            double pixelCameraY = pixelScreenY * Math.Tan(fovYRad / 2);
            Point3d rayDirectionInCameraSpace = new Point3d(pixelCameraX, pixelCameraY, -1);
            DirectionVector3d rayDirectionInWorldSpace = new DirectionVector3d(rayDirectionInCameraSpace).Normalize();
            return new Ray(rayDirectionInWorldSpace, Position);
        }

        public IEnumerable<(Ray,Point)> GetRaysPixels()
        {
            for(int i=0; i < Resolution.Width; i++)
            {
                for (int j = 0; j < Resolution.Height; j++)
                {
                    yield return (GetRayForPixel(i, j), new Point(i, j));
                }
            }
        }
    }
}
