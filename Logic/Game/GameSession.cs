using System;
using System.Collections.Generic;
using System.Text;

namespace BuisnessLogic.Game
{
    public enum GameTasks { FindImposter, Send, UpdateMinion, CreateNew }
    public class GameSession : IGameSession
    {
        private readonly ILogic _logic;
        private readonly GameStatistic _statistic;
        private readonly List<IGameTask> _tasks;
        private readonly Random _random = new Random();

        public event Action? TaskChanged;

        public GameTasks CurrentTask =>_statistic.CurrentTask;
        public int? ImposterID => _statistic.ImposterID;
        public string? GruText => _statistic.GruText;

        public GameSession(ILogic logic, IEnumerable<IGameTask> tasks)
        {
            _logic = logic;
            _tasks = tasks.ToList();
            _statistic = new GameStatistic { CurrentTask = GameTasks.CreateNew };
            NextTask();
        }

        /// <summary>
        /// Рандомно вызывает следущее задание
        /// </summary>
        private void NextTask()
        {
            while (true)
            {
                var randomTask = _tasks[_random.Next(_tasks.Count)];
                _statistic.CurrentTask = randomTask.TaskType;
                randomTask.Generate(_statistic, _logic);
                if (_statistic.GruText != null)
                {
                    break;
                }
            }
            TaskChanged?.Invoke();
        }

        public bool ImposterExist()
        {
            return _statistic.ImposterID.HasValue;
        }
        public bool CanSend(string key)
        {
            return _statistic.CurrentTask == GameTasks.Send && key == _statistic.KeyHeight;
        }
        public bool CanDelete(int id)
        {
            return _statistic.UpdateID != id;
        }
        public void CompleteCreate()
        {
            if (_statistic.CurrentTask != GameTasks.CreateNew) return;
            if (_statistic.CountMinions.HasValue && _logic.GetALlMinions().Count >= _statistic.CountMinions)
            {
                NextTask();
            }
        }
        public void CompleteImposter(int id)
        {
            if (_statistic.CurrentTask != GameTasks.FindImposter) return;
            if (_statistic.ImposterID == id)
            {
                NextTask();
            }
        }
        public void CompleteUpdate(int id)
        {
            if (_statistic.CurrentTask != GameTasks.UpdateMinion) return;
            if (_statistic.UpdateID == id)
            {
                NextTask();
            }
        }
        public void CompleteSend()
        {
            if (_statistic.CurrentTask != GameTasks.Send) return;
            NextTask();
        }
    }

}
