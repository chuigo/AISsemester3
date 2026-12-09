using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class MinionEventArgs :EventArgs
    {
        public int ID {  get;}
        public string? Name { get;}
        public int? Height { get;}
        public bool? HasTwoEyes { get;}
        /// <summary>
        /// Конструктор для добавления
        /// </summary>
        /// <param name="name">имя</param>
        /// <param name="height">рост</param>
        /// <param name="hasTwoEyes">2 глаза или нет</param>
        public MinionEventArgs(string name, int height, bool hasTwoEyes)
        {
            Name = name;
            Height = height;
            HasTwoEyes = hasTwoEyes;
        }
        /// <summary>
        /// Конструктор для удаления, отправки на задание
        /// </summary>
        /// <param name="id">id</param>
        public MinionEventArgs(int id)
        {
            ID = id;
        }
        /// <summary>
        /// Конструктор для обновления
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="name">имя</param>
        /// <param name="height">рост</param>
        /// <param name="hasTwoEyes">2 глаза или нет</param>
        public MinionEventArgs(int id, string? name, int? height, bool? hasTwoEyes)
        {
            ID = id;
            Name = name;
            Height = height;
            HasTwoEyes = hasTwoEyes;
        }

        /// <summary>
        /// конструктор для отрисовки
        /// </summary>
        /// <param name="heigth">рост</param>
        /// <param name="hasTwoEyes">2 глаза или нет</param>
        public MinionEventArgs(int heigth, bool hasTwoEyes)
        {
            Height = heigth;
            HasTwoEyes = hasTwoEyes;
        }
    }
}
