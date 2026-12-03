using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public interface IUpdateView
    {
        /// <summary>
        /// Событие, что введенные данные изменены
        /// </summary>
        event Action<MinionEventArgs> InputChanged;
        /// <summary>
        /// Событие, что нажата кнопка сохранения изменений
        /// </summary>
        event Action<MinionEventArgs> SaveClicked;
        /// <summary>
        /// открывает вью
        /// </summary>
        void RunView();
        /// <summary>
        /// Отображает миньона с выбранными параметрами
        /// </summary>
        /// <param name="bodyType">параметр роста</param>
        /// <param name="twoEyes">кол-во глаз</param>
        void ShowPreview(BodyType bodyType, bool twoEyes);
        /// <summary>
        /// Выводит первоначальную информацию об  изменяемом миньоне
        /// </summary>
        /// <param name="minion">миньон</param>
        void SetMinion(MinionDTO minion);
        /// <summary>
        /// Отображает сообщение об ошибке
        /// </summary>
        /// <param name="message">текст сообщения</param>
        void ShowError(string message);
        /// <summary>
        /// Закрывает вью с сообщением
        /// </summary>
        /// <param name="message">текст сообщения</param>
        void CloseView(string message);

    }
}
