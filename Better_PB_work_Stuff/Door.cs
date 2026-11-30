using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Better_PB_work_Stuff
{
    public class Door : Tile
    {
        public Door(int x, int y) : base(x, y)
        {
            base.X = x;
            base.Y = y;
            base.CanWalk = false;
        }
    }
}
