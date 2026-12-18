using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Shared;
namespace WpfApp1
{

    /// <summary>
    /// Определяет, какие картинки соответствуют параметрам миньона
    /// </summary>
    public class ImageSelector
    {
        private static ImageSource Load(string name)
        {
            var uri = new Uri($"pack://application:,,,/{name}.png");
            return new BitmapImage(uri);
        }

        public ImageSource BodyImage(BodyType bodyType)
        {
            switch (bodyType)
            {
                case BodyType.Short: return Load("Short");
                case BodyType.Medium: return Load("Medium");
                case BodyType.High: return Load("High");
                default: return Load("Short");
            }
        }

        public ImageSource EyesImage(bool twoEyes)
        {
            return twoEyes ? Load("TwoEyes") : Load("OneEye");
        }
    }
    }

