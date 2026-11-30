using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Better_PB_work_Stuff
{
    public class Room
    {
        public List<List<Tile>> AllTiles = new List<List<Tile>>();
        public int Rows;
        public int Cols;

        public Room(int rows, int columns)
        {
            int currentRow = 1;
            while (currentRow != rows)
            {
                int currentColumn = 1;
                while(currentColumn != columns)
                {
                    if (currentRow == 1 || currentColumn == 1)
                    {
                        AllTiles.Last().Add(new Wall(currentColumn, currentRow));
                        currentColumn++;
                    }
                    else
                    {
                        AllTiles.Last().Add(new Tile(currentColumn, currentRow));
                        currentColumn++;
                    }
                   
                }
                AllTiles.Add(new List<Tile>());
                currentRow++;
            }
            Rows = rows;
            Cols = columns;
        }

        public void MakeWallTile(int x, int y)
        {
            AllTiles[y][x] = new Wall(x, y);
        }
        public void MakeGroundTile(int x, int y)
        {
            AllTiles[y][x] = new Ground(x, y);
        }
    }
}
