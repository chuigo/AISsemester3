using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class GroupingEventArgs : EventArgs
    {
        public int GroupingIndex {  get; }
        public GroupingEventArgs(int groupingIndex)
        {
            GroupingIndex = groupingIndex;
        }
    }
}
