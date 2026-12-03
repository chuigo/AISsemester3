using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class GameEventArgs : EventArgs
    {
        public List<MinionDTO> minions { get; }
        public string grutext { get; }

        public GameEventArgs(List<MinionDTO> minions, string grutext)
        {
            this.minions = minions;
            this.grutext = grutext;
        }
    }
}
