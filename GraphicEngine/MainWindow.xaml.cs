using Common2D;
using Common2D.ColorScheme;
using Common3D.Algebra;
using Common3D.Shapes;
using GraphicStage.Stage;
using GraphicStage.StageItems;
using GraphicStage.TexturesItems;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GraphicEngine
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        WriteableBitmap bitmap;
        PixelMap<BGRA> pixels = PixelMap.GetBGRAPixelMap();

        public MainWindow()
        {
            InitializeComponent();

            bitmap = new WriteableBitmap(
            this.pixels.Width, this.pixels.Height,
            96, 96,
            PixelFormats.Bgra32,
            null
        );

            Display.Source = bitmap;

            Stage stage = new Stage(600, 600, 600);
            stage.AddStageItem(new StageBall(100,new Point3d(300,300,0),DirectionVector3d.Ahead));
            Camera main = new Camera(new Resolution2D(this.pixels.Width, this.pixels.Height), new Point3d(300, 300, 300), new DirectionVector3d(new Point3d(0,0,-1)));
            main.FieldOfViewXRadians = 1;
            main.FieldOfViewYRadians = 1;
            stage.AddStageItem(main);

            var Rays = main.GetRaysPixels();
            var items = stage.GetItemsByType<ITexture>().ToArray();
            var rawPixels = Rays.Select(ray =>
            {
                var hits = items.Select(item => item.Intersect(ray.Item1).ToArray()).Where(hit => hit.Length > 0).OrderBy(hit => (hit[0].Item1 - ray.Item1.Origin).Length);
               
                return hits.Any() ? (ray.Item2, hits.First()[0].Item2) : (ray.Item2, BGRA.Green);

            }).OrderBy(pixel => pixel.Item1.Y * main.Resolution.Width + pixel.Item1.X).Select(pixel => pixel.Item2);


            Draw(rawPixels);
        }

        void Draw(IEnumerable<BGRA> rawPixels)
        {
            bitmap.Lock();

            unsafe
            {
                byte* pixels = (byte*)bitmap.BackBuffer;
                byte[] pixelsArray = rawPixels.SelectMany(p => p.ToBGRABytes()).ToArray();
                for (int i = 0; i < pixelsArray.Length; i++)
                {
                    pixels[i] = pixelsArray[i];
                }
            }

            bitmap.AddDirtyRect(
                new Int32Rect(0, 0, pixels.Width, pixels.Height)
            );

            bitmap.Unlock();
        }
    }
}