using GraphicStage.StageItems;
using System;
using System.Collections.Generic;
using System.Text;

namespace GraphicStage.Stage
{
    public class Stage
    {
        public List<IStageItem> StageItems { get; set; } = new List<IStageItem>();
        public double Width { get; set; } //X
        public double Height { get; set; } //Y
        public double Depth { get; set; } //Z

        public Stage(double width, double height, double depth)
        {
            Width = width;
            Height = height;
            Depth = depth;
        }

        public void AddStageItem(IStageItem item)
        {
            StageItems.Add(item);
        }

        public IEnumerable<T> GetItemsByType<T>() where T : IStageItem
        {
            foreach (var item in StageItems)
            {
                if (item is T typedItem)
                {
                    yield return typedItem;
                }
            }
        }

    }
}
