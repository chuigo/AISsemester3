using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp.Properties;
using Shared;
namespace WinFormsApp
{

    /// <summary>
    /// Определяет, какие картинки соответствуют параметрам миньона
    /// </summary>
    public class ImageSelector
    {
        /// <summary>
        /// Возвращает изображение тела в зависимости от роста
        /// </summary>
        public Image BodyImage(BodyType bodyType)
        {
            
            switch (bodyType)
            {
                case BodyType.Short: return Resources.Short;
                case BodyType.Medium: return Resources.Medium;
                case BodyType.High: return Resources.High;
                default: return Resources.Short;
            }
        }
        /// <summary>
        /// Возвращает изображение глаз
        /// </summary>
        public Image EyesImage(bool twoeyes)
        {
            if (twoeyes) { return Resources.TwoEyes; }
            return Resources.OneEye;
        }
    }
}
