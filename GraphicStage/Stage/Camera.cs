using Common3D.Algebra;
using GraphicStage.StageItems;
using System;
using System.Collections.Generic;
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
        public double FieldOfViewX { get; set; } = 60.0;
        public double FieldOfViewY { get; set; } = 60.0;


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
    }
}
