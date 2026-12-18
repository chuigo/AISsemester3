using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Shared;

namespace WpfApp1
{
    /// <summary>
    /// Отвечает за отрисовку изображения миньона
    /// </summary>
    public class ImageRender
    {
        private readonly ImageSelector _selector;

        public ImageRender(ImageSelector selector)
        {
            _selector = selector;
        }

        public ImageSource Render(Size size, BodyType height, bool twoEyes, bool isImposter = false)
        {
            var visual = new DrawingVisual();
            using (var dc = visual.RenderOpen())
            {
                dc.DrawImage(_selector.BodyImage(height), new Rect(0, 0, size.Width, size.Height));
                dc.DrawImage(_selector.EyesImage(twoEyes), new Rect(0, 0, size.Width, size.Height));
            }

            var bmp = new RenderTargetBitmap((int)size.Width, (int)size.Height, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(visual);
            return bmp;
        }
    }
}
