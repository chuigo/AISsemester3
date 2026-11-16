using System;
using System.Collections.Generic;
using System.Text;

namespace BuisnessLogic.Game
{
    public class CreateTask: IGameTask
    {
        private Random random = new Random();
        public GameTasks TaskType => GameTasks.CreateNew;
        public void Generate(GameStatistic statistic, ILogic logic) 
        {
            int needToCreate = random.Next(1, 5);
            statistic.GruText = $"Для учета требуется добавить {needToCreate} миньонов";
            statistic.CountMinions = logic.GetALlMinions().Count + needToCreate;
        }
    }
}
