using System;
using System.Collections.Generic;
using System.Text;

namespace BuisnessLogic.Game
{
    public class FindImpostorTask: IGameTask
    {
        private Random random = new Random();
        public GameTasks TaskType => GameTasks.FindImposter;
        public void Generate(GameStatistic statistic, ILogic logic) 
        {
            var minions = logic.GetALlMinions();
            if (minions.Count != 0)
            {
                var imposter = minions[random.Next(minions.Count)];
                statistic.ImposterID = imposter.ID;
                statistic.GruText = $"Я тут узнал, что среди миньонов есть один предатель.\nЭто {imposter}\nСрочно удали его!";
            }
        }
    }
}
