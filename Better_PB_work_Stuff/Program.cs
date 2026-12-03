namespace Better_PB_work_Stuff
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player(1, 1, new Room(5, 5));
            player.Play();
        }
    }
}
