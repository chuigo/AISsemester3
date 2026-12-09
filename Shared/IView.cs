using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public interface IView
    {    
        /// <summary>
        /// Событие старта игры
        /// </summary>
        public event Action StartGameClicked;
        /// <summary>
        /// Сообщает, что нажата кнопка получения миньонов
        /// </summary>
        public event Action GetMinions;
        /// <summary>
        /// Сообщает, что нажата кнопка добавления миньона
        /// </summary>
        public event Action AddMinionRequested;
        /// <summary>
        /// Сообщает, что нажата кнопка удаления миньона 
        /// </summary>
        public event Action DeleteMinionClicked;
        /// <summary>
        /// Сообщает, что нажата кнопка обновления миньона
        /// </summary>
        public event Action UpdateMinionClicked;
        /// <summary>
        /// Сообщает, что выбрана категория группировки миньонов
        /// </summary>
        public event Action<GroupingEventArgs> GroupingSelected;
        /// <summary>
        /// Сообщает, что нажата кнопка отправки миньона
        /// </summary>
        public event Action<MinionEventArgs> MinionSendClicked;
        /// <summary>
        /// Сообщает, что изменен текст поиска миньонов
        /// </summary>
        public event Action<string> SearchTextChanged;

        /// <summary>
        /// Показывает список миньонов
        /// </summary>
        /// <param name="minions">список миньонов</param>
        public void ShowMinions(List<MinionDTO> minions, bool canSend = false);

        /// <summary>
        /// Показывает ошибку
        /// </summary>
        /// <param name="message">сообщение об ошибке</param>
        public void ShowError(string message);

        /// <summary>
        /// Перерисовывает экран
        /// </summary>
        /// <param name="gruText">Текст Грю</param>
        /// <param name="minions">Список миньонов</param>
        public void RefreshView(string gruText, List<MinionDTO> minions);

        /// <summary>
        /// Выводит результат поиска по имени
        /// </summary>
        /// <param name="minions">список с совпадениями</param>
        /// <param name="searchText">имя</param>
        public void RenderSearchResults(List<MinionDTO> minions, string searchText);
        /// <summary>
        /// Запршаивает id миньона
        /// </summary>
        /// <returns>id или null</returns>
        public int? RequestMinionId();
        /// <summary>
        /// Открывает вью с добавлением
        /// </summary>
        public IAddView ShowAddView();
        /// <summary>
        /// Открывает вью с изменением миньона
        /// </summary>
        public IUpdateView ShowUpdateView();
    }
}
