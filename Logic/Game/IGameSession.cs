using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.Data.SqlClient.Internal.SqlClientEventSource;

namespace BuisnessLogic.Game
{
    public interface IGameSession
    {
        event Action? TaskChanged;
        GameTasks CurrentTask { get; }
        int? ImposterID { get; }
        public string? GruText { get; }

        /// <summary>
        /// Проверяет, остался ли еще предатель
        /// </summary>
        /// <returns>bool есть ли предатель</returns>
        public bool ImposterExist();

        /// <summary>
        /// Проверяет, можно ли отправить на задание данную категорию миньонов
        /// </summary>
        /// <param name="key">категория миньонов</param>
        /// <returns>bool можно ли отправить</returns>
        public bool CanSend(string key);

        /// <summary>
        /// Проверяет, можно ли удалить миньона с выбранным id
        /// </summary>
        /// <param name="id">id</param>
        /// <returns>bool можно ли удалить</returns>
        public bool CanDelete(int id);

        /// <summary>
        /// Проверяет, выполнены ли условия задания и завершает задание на добавление миньонов
        /// </summary>
        public void CompleteCreate();

        /// <summary>
        /// Проверяет, выполнены ли условия задания и завершает задание на нахождение предателя
        /// </summary>
        /// <param name="id">id предателя</param>
        public void CompleteImposter(int id);

        /// <summary>
        /// Проверяет, выполнены ли условия задания и завершает задание на обновление миньона
        /// </summary>
        /// <param name="id">id обновленного миньона</param>
        public void CompleteUpdate(int id);

        /// <summary>
        /// Проверяет, выполнены ли условия задания и завершает задание на отправку миньона
        /// </summary>
        public void CompleteSend();
    }
}
