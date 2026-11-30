using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Better_PB_work_Stuff
{
    public class Ground : Tile
    {
        public Ground(int x, int y) : base(x, y)
        {
            base.X = x;
            base.Y = y;
            base.CanWalk = true;
        }
    }
}
