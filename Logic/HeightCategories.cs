using System;
using System.Collections.Generic;
using System.Text;
using Shared;
namespace BuisnessLogic
{
    /// <summary>
    /// Хранит список со всеми категориями роста
    /// </summary>
    public class HeightCategories
    {
        public const int MinHeight = 90;
        public const int MiddleHeight = 110;
        public const int HighHeight = 125;
        public const int MaxHeight = 140;
        public static readonly List<HeightCategory> categories = new List<HeightCategory>
    {
        new("Низкий",   MinHeight,   MiddleHeight),
        new("Средний",  MiddleHeight, HighHeight),
        new("Высокий",  HighHeight,  MaxHeight+1)
    };
        public static BodyType ToBodyType(int groupingIndex)
        {
            switch(groupingIndex)
            {

                case 1: return BodyType.Short;
                case 2: return BodyType.Medium;
                case 3: return BodyType.High;
                default: throw new ArgumentOutOfRangeException(nameof(groupingIndex));
            };
        }
    }
}
