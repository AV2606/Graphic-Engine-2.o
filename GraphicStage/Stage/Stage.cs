using GraphicStage.StageItems;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraphicStage.Stage
{
    public class Stage
    {
        public List<IStageItem> StageItems { get; set; } = new List<IStageItem>();

        public Stage() { }

    }
}
