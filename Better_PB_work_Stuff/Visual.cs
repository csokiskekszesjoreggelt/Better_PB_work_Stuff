using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Better_PB_work_Stuff
{
    public class Visual
    {
        // " █ ▓ ▒ ░ "
        /*
           "█" -> player
           " " -> wall
           "░" -> empty farmland
           "▒" -> not empty farmland
           "#" -> door
           "▓" -> ground
         */
        public static void ShowCurrentRoom(Room room, int PPosX, int PPosY)
        {
            foreach (List<Tile> row in room.AllTiles)
            {
                foreach (Tile ti in row)
                {

                }
            }
        }
    }
}
