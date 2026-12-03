using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Better_PB_work_Stuff
{
    public class Tile
    {
        public int X;
        public int Y;
        public bool CanWalk;
        public string Type;
        public bool IsDoor;
        public Room GoToRoom;
        public int GoX;
        public int GoY;

        public Tile(int x, int y, bool canWalk)
        {
            X = x;
            Y = y;
            CanWalk = canWalk;
            IsDoor = false;
        }

        public Tile(int x, int y, bool canWalk, Room goroom, int goX, int goY)
        {
            X = x;
            Y = y;
            CanWalk = canWalk;
            IsDoor = true;
            GoToRoom = goroom;
            GoX = goX;
            GoY = goY;
        }

    }
}
