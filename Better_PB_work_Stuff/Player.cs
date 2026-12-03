using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Better_PB_work_Stuff
{
    public class Player
    {
        public string Tile;

        public Player(string tile)
        {
            Tile = tile;
        }
        public void Move(char direction, Room room)
        {
            string[] temp = Tile.Split(';');
            char letter = temp[0][0];
            int number = int.Parse(temp[1]);
            char newLetter = letter;
            int newNumber = number;
            switch (direction)
            {
                case 'N': 
                    newLetter = (char)(letter - 1); 
                    break;
                case 'S': 
                    newLetter = (char)(letter + 1); 
                    break;
                case 'W': 
                    newNumber = number - 1; 
                    break;
                case 'E': 
                    newNumber = number + 1; 
                    break;
            }
            string targetId = $"{newLetter};{newNumber}";
            foreach (Tile t in room.Tiles)
            {
                if (t.Id == targetId && t.Type != "Wall")
                {
                    Tile = targetId;
                    return;
                }
            }
        }
    }
}
