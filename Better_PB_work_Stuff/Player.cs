using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Better_PB_work_Stuff
{
    public class Player
    {
        public int PosX;
        public int PosY;
        public Room CurrentRoom;

        public Player(int x, int y, Room room)
        {
            PosX = x;
            PosY = y;
            CurrentRoom = room;
        }
        public void movement()
        {
            bool control = true;
            while (control)
            {
                ConsoleKey keyPress = Console.ReadKey(true).Key;
                if(keyPress == ConsoleKey.UpArrow && CurrentRoom.AllTiles[PosY - 1][PosX].CanWalk==true)
                {
                    PosY--;
                }
                else if (keyPress == ConsoleKey.DownArrow && CurrentRoom.AllTiles[PosY + 1][PosX].CanWalk == true)
                {
                    PosY++;
                }
                else if (keyPress == ConsoleKey.LeftArrow && CurrentRoom.AllTiles[PosY][PosX - 1].CanWalk == true)
                {
                    PosX--;
                }
                else if (keyPress == ConsoleKey.RightArrow && CurrentRoom.AllTiles[PosY][PosX + 1].CanWalk == true)
                {
                    PosX++;
                }
                else if (keyPress == ConsoleKey.Escape)
                {
                    control = false;
                    Environment.Exit(0);
                }

                if (CurrentRoom.AllTiles[PosY][PosX].IsDoor)
                {
                    CurrentRoom = CurrentRoom.AllTiles[PosY][PosX].GoToRoom;
                    PosX = CurrentRoom.AllTiles[PosY][PosX].GoX;
                    PosY = CurrentRoom.AllTiles[PosY][PosX].GoY;
                }
            }
        }
    }
}
