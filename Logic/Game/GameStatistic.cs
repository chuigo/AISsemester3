using System;
using System.Collections.Generic;
using System.Text;

namespace BuisnessLogic.Game
{
    /// <summary>
    /// Хранит текущее состояние игры
    /// </summary>
    public class GameStatistic
    {
        public GameTasks CurrentTask { get; set; }
        public int? CountMinions { get; set; }
        public int? ImposterID { get; set; }
        public string? KeyHeight { get; set; }
        public int? UpdateID { get; set; }
        public string? GruText { get; set; }
    }
}
