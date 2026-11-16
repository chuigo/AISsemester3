using System;
using System.Collections.Generic;
using System.Text;

namespace BuisnessLogic.Game
{
    public class UpdateTask: IGameTask
    {
        private Random random = new Random();
        public GameTasks TaskType => GameTasks.UpdateMinion;
        public void Generate(GameStatistic statistic, ILogic logic) 
        {
            var minions = logic.GetALlMinions();
            if (minions.Count != 0)
            {
                var minion = minions[random.Next(minions.Count)];
                statistic.UpdateID = minion.ID;
                statistic.GruText = $"Слушай, {minion}\nявно неправильно занесен в список. Попробуй изменить его данные";
            }
        }
    }
}
