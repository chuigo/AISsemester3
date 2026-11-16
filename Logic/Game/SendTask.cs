using System;
using System.Collections.Generic;
using System.Text;

namespace BuisnessLogic.Game
{
    public class SendTask: IGameTask
    {
        private Random random = new Random();
        public GameTasks TaskType => GameTasks.Send;
        public void Generate(GameStatistic statistic, ILogic logic) 
        {
            var height = logic.GroupByHeight().Keys.ToList();
            statistic.KeyHeight = height.ElementAt(random.Next(height.Count));
            statistic.GruText = $"Мне тут нужен {statistic.KeyHeight} миньон. Сгруппируй миньонов по росту и отправь нужного на задание";
        }
    }
}
