namespace Better_PB_work_Stuff
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Room room1 = new Room(RoomGenerator.Room1Generate());
            Player player = new Player("j;26");
            Tile current;
            foreach (Tile tile in room1.Tiles)
            {
                if (tile.Id == player.Tile)
                {
                    current = tile;
                }
            }
            bool controlling = true;
            bool music = true;
            Visual.Allignment();
            ConsoleKey input = Console.ReadKey(true).Key; 
            while (controlling)
            {
                Visual.Room(room1, player.Tile);
                input = Console.ReadKey(true).Key;
                switch (input)
                {
                    case ConsoleKey.W or ConsoleKey.UpArrow:
                        player.Move('N', room1);
                        break;
                    case ConsoleKey.S or ConsoleKey.DownArrow:
                        player.Move('S', room1);
                        break;
                    case ConsoleKey.A or ConsoleKey.LeftArrow:
                        player.Move('W', room1);
                        break;
                    case ConsoleKey.D or ConsoleKey.RightArrow:
                        player.Move('E', room1);
                        break;
                    case ConsoleKey.Escape:
                        Environment.Exit(0);
                        break;
                    case ConsoleKey.G:
                        if (music)
                        {
                            
                        }
                        else
                        {
                            
                        }
                        break;
                }
            }
        }
    }
}
