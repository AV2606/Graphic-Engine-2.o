using Common3D.Algebra;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace GraphicStage.StageItems
{
    public interface IStageItem
    {
        Point3d Position { get; set; }
        DirectionVector3d Direction { get; set; }
    }
}
