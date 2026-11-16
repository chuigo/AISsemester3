using System;
using System.Collections.Generic;
using System.Text;

namespace BuisnessLogic.Game
{
    /// <summary>
    /// Интерфейс для описания задания
    /// </summary>
    public interface IGameTask
    {
        GameTasks TaskType { get; }
        /// <summary>
        /// Генерирует задание
        /// </summary>
        /// <param name="statistic">игровая статистика</param>
        /// <param name="logic">бизнес-логика</param>
        public void Generate(GameStatistic statistic, ILogic logic);
    }
}
