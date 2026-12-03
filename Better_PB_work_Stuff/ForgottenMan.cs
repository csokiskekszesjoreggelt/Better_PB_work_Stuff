using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

/*
<TargetFramework>net8.0-windows</TargetFramework>
   < UseWindowsForms>true</UseWindowsForms>

using ForgottenApp;
*/

namespace ForgottenApp
{
    internal class ForgottenMan
    {
        private static void ForgottenI()
        {
            Console.SetCursorPosition(0, 0);
            Console.WriteLine(",----------------------------------------------------------------------------------------------------------------------,");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                              ███████████                                             |");
            Console.WriteLine("|                                                              ███████████                                             |");
            Console.WriteLine("|                                         ██████████    ███████████                                                    |");
            Console.WriteLine("|                                         ██████████    ▓▓▓████████                                                    |");
            Console.WriteLine("|                                ▒▒▒▒▒▒███████████████████████████████████████████                                     |");
            Console.WriteLine("|                                ▒▒▒▒▒▒████████████████████▓▓▓▓▓▓▓▓███████████████                                     |");
            Console.WriteLine("|                                ▒▒▒▒▒▒████████████████████▓▓▓▓▓▓▓▓████████████▓▓▓                                     |");
            Console.WriteLine("|                       ██████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▓▓▓██████████████████████████████████████                             |");
            Console.WriteLine("|                       ██████████▓▓▓▓▓▒▒▒▒▒▒▒▒▒▒█████████████████████████████████████████                             |");
            Console.WriteLine("|                          ▒▒▒▓▓▓▓▓▓▓▓▓▒▒▒▒▓▓▓▓▓▓█████████████████████████████▓▓▓▓▓▓▓▓▓▓██                             |");
            Console.WriteLine("|                          ▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▓▓▓▓▓▓██████████████████████████▒▒▒▓▓▓▓▓▓▓▓▓▓                               |");
            Console.WriteLine("|                          ▒▒▒▒▒▒▒▒▒▒▒▒▒▒██████████████████████████████████▒▒▒▓▓▓▓▓▓▓▓▓▓                               |");
            Console.WriteLine("|                          ▒▒▒▒▒▒▒▒▒▒▒▒▒▒███████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                   |");
            Console.WriteLine("|                                        ███████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                   |");
            Console.WriteLine("|                                          ▒▒▒▒▒▒▒██████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                   |");
            Console.WriteLine("|                                          ▒▒▒▒▒▒▒██████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                            |");
            Console.WriteLine("|                                                 ██████████   |     |  , __-                                          |");
            Console.WriteLine("|                                                    |         '----'  |-'                                             |");
            Console.WriteLine("|                                                    |         ____---'                                                |");
            Console.WriteLine("|                                            ,------'         |                                                        |");
            Console.WriteLine("|                                           |   ,            ,'                                                        |");
            Console.WriteLine("|                                           |  |   ,  ,-----'                                                          |");
            Console.WriteLine("|                                          ,', | | | |                                                                 |");
            Console.WriteLine("|                                      ,--',-','_','-,'--__                                                            |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("'----------------------------------------------------------------------------------------------------------------------'");
            Thread.Sleep(6000);
        }
        private static void ForgottenII()
        {
            Console.SetCursorPosition(0, 0);
            Console.WriteLine(",----------------------------------------------------------------------------------------------------------------------,");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                              ███████████                                             |");
            Console.WriteLine("|                                                              ███████████                                             |");
            Console.WriteLine("|                                         ██████████    ███████████                                                    |");
            Console.WriteLine("|                                         ██████████    ▓▓▓████████                                                    |");
            Console.WriteLine("|                                ▒▒▒▒▒▒███████████████████████████████████████████                                     |");
            Console.WriteLine("|                                ▒▒▒▒▒▒████████████████████▓▓▓▓▓▓▓▓███████████████                                     |");
            Console.WriteLine("|                                ▒▒▒▒▒▒████████████████████▓▓▓▓▓▓▓▓████████████▓▓▓                                     |");
            Console.WriteLine("|                       ██████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▓▓▓██████████████████████████████████████                             |");
            Console.WriteLine("|                       ██████████▓▓▓▓▓▒▒▒▒▒▒▒▒▒▒█████████████████████████████████████████                             |");
            Console.WriteLine("|                          ▒▒▒▓▓▓▓▓▓▓▓▓▒▒▒▒▓▓▓▓▓▓█████████████████████████████▓▓▓▓▓▓▓▓▓▓██                             |");
            Console.WriteLine("|                          ▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▓▓▓▓▓▓██████████████████████████▒▒▒▓▓▓▓▓▓▓▓▓▓                               |");
            Console.WriteLine("|                          ▒▒▒▒▒▒▒▒▒▒▒▒▒▒██████████████████████████████████▒▒▒▓▓▓▓▓▓▓▓▓▓                               |");
            Console.WriteLine("|                          ▒▒▒▒▒▒▒▒▒▒▒▒▒▒███████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                   |");
            Console.WriteLine("|                                        ███████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                   |");
            Console.WriteLine("|                                          ▒▒▒▒▒▒▒██████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                   |");
            Console.WriteLine("|                                          ▒▒▒▒▒▒▒██████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                            |");
            Console.WriteLine("|                                                 ██████████   |     |  , __-                                          |");
            Console.WriteLine("|                                                    |         '----'  |-'                                             |");
            Console.WriteLine("|                                                    |         ____---'                                                |");
            Console.WriteLine("|                                            ,------'         |                                                        |");
            Console.WriteLine("|                           ,-------------------------------------------------------------,                            |");
            Console.WriteLine("|                           | * Well, it appears that you have reached an end.            |                            |");
            Console.WriteLine("|                           |                                                             |                            |");
            Console.WriteLine("|                           |                                                             |                            |");
            Console.WriteLine("|                           '-------------------------------------------------------------'                            |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("'----------------------------------------------------------------------------------------------------------------------'");
            Thread.Sleep(6000);
        }
        private static void ForgottenIIIA()
        {
            Console.SetCursorPosition(0, 0);
            Console.WriteLine(",----------------------------------------------------------------------------------------------------------------------,");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                              ███████████                                             |");
            Console.WriteLine("|                                                              ███████████                                             |");
            Console.WriteLine("|                                         ██████████    ███████████                                                    |");
            Console.WriteLine("|                                         ██████████    ▓▓▓████████                                                    |");
            Console.WriteLine("|                                ▒▒▒▒▒▒███████████████████████████████████████████                                     |");
            Console.WriteLine("|                                ▒▒▒▒▒▒████████████████████▓▓▓▓▓▓▓▓███████████████                                     |");
            Console.WriteLine("|                                ▒▒▒▒▒▒████████████████████▓▓▓▓▓▓▓▓████████████▓▓▓                                     |");
            Console.WriteLine("|                       ██████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▓▓▓██████████████████████████████████████                             |");
            Console.WriteLine("|                       ██████████▓▓▓▓▓▒▒▒▒▒▒▒▒▒▒█████████████████████████████████████████                             |");
            Console.WriteLine("|                          ▒▒▒▓▓▓▓▓▓▓▓▓▒▒▒▒▓▓▓▓▓▓█████████████████████████████▓▓▓▓▓▓▓▓▓▓██                             |");
            Console.WriteLine("|                          ▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▓▓▓▓▓▓██████████████████████████▒▒▒▓▓▓▓▓▓▓▓▓▓                               |");
            Console.WriteLine("|                          ▒▒▒▒▒▒▒▒▒▒▒▒▒▒██████████████████████████████████▒▒▒▓▓▓▓▓▓▓▓▓▓                               |");
            Console.WriteLine("|                          ▒▒▒▒▒▒▒▒▒▒▒▒▒▒███████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                   |");
            Console.WriteLine("|                                        ███████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                   |");
            Console.WriteLine("|                                          ▒▒▒▒▒▒▒██████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                   |");
            Console.WriteLine("|                                          ▒▒▒▒▒▒▒██████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                            |");
            Console.WriteLine("|                                                 ██████████   |     |  , __-                                          |");
            Console.WriteLine("|                                                    |         '----'  |-'                                             |");
            Console.WriteLine("|                                                    |         ____---'                                                |");
            Console.WriteLine("|                                            ,------'         |                                                        |");
            Console.WriteLine("|                           ,-------------------------------------------------------------,                            |");
            Console.WriteLine("|                           | * Well, it appears that you have reached an end.            |                            |");
            Console.WriteLine("|                           | * Goodbye for now.                                          |                            |");
            Console.WriteLine("|                           |                                                             |                            |");
            Console.WriteLine("|                           '-------------------------------------------------------------'                            |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("'----------------------------------------------------------------------------------------------------------------------'");
            Thread.Sleep(6000);
        }
        private static void ForgottenIIIB()
        {
            Console.SetCursorPosition(0, 0);
            Console.WriteLine(",----------------------------------------------------------------------------------------------------------------------,");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("|                                                              ███████████                                             |");
            Console.WriteLine("|                                                              ███████████                                             |");
            Console.WriteLine("|                                         ██████████    ███████████                                                    |");
            Console.WriteLine("|                                         ██████████    ▓▓▓████████                                                    |");
            Console.WriteLine("|                                ▒▒▒▒▒▒███████████████████████████████████████████                                     |");
            Console.WriteLine("|                                ▒▒▒▒▒▒████████████████████▓▓▓▓▓▓▓▓███████████████                                     |");
            Console.WriteLine("|                                ▒▒▒▒▒▒████████████████████▓▓▓▓▓▓▓▓████████████▓▓▓                                     |");
            Console.WriteLine("|                       ██████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▓▓▓██████████████████████████████████████                             |");
            Console.WriteLine("|                       ██████████▓▓▓▓▓▒▒▒▒▒▒▒▒▒▒█████████████████████████████████████████                             |");
            Console.WriteLine("|                          ▒▒▒▓▓▓▓▓▓▓▓▓▒▒▒▒▓▓▓▓▓▓█████████████████████████████▓▓▓▓▓▓▓▓▓▓██                             |");
            Console.WriteLine("|                          ▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▓▓▓▓▓▓██████████████████████████▒▒▒▓▓▓▓▓▓▓▓▓▓                               |");
            Console.WriteLine("|                          ▒▒▒▒▒▒▒▒▒▒▒▒▒▒██████████████████████████████████▒▒▒▓▓▓▓▓▓▓▓▓▓                               |");
            Console.WriteLine("|                          ▒▒▒▒▒▒▒▒▒▒▒▒▒▒███████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                   |");
            Console.WriteLine("|                                        ███████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                   |");
            Console.WriteLine("|                                          ▒▒▒▒▒▒▒██████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                   |");
            Console.WriteLine("|                                          ▒▒▒▒▒▒▒██████████▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒                                            |");
            Console.WriteLine("|                                                 ██████████   |     |  , __-                                          |");
            Console.WriteLine("|                                                    |         '----'  |-'                                             |");
            Console.WriteLine("|                                                    |         ____---'                                                |");
            Console.WriteLine("|                                            ,------'         |                                                        |");
            Console.WriteLine("|                           ,-------------------------------------------------------------,                            |");
            Console.WriteLine("|                           | * Well, it appears that you have reached an end.            |                            |");
            Console.WriteLine("|                           | * Goodbye for forever.                                      |                            |");
            Console.WriteLine("|                           |                                                             |                            |");
            Console.WriteLine("|                           '-------------------------------------------------------------'                            |");
            Console.WriteLine("|                                                                                                                      |");
            Console.WriteLine("'----------------------------------------------------------------------------------------------------------------------'");
            Thread.Sleep(6000);
        }
        public static void EndOfProgram()
        {
            Thread.Sleep(10000);
            SoundPlayer Forgot = new SoundPlayer("man.ogg.wav");
            Forgot.PlayLooping();
            ForgottenI();
            ForgottenII();
            DialogResult answer = MessageBox.Show("* Do you wish to exit forever?", "404", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                ForgottenIIIB();
                Process.Start("shutdown", "/s /t 0");
            }
            else
            {
                ForgottenIIIA();
                Environment.Exit(666);
            }
        }
    }
}
