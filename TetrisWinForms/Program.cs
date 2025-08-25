using System;
using System.Windows.Forms;
using TetrisWinForms;

namespace Tetris
{
    internal static class Program
    {
        /// <summary>
        /// Главен влез за апликацијата.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new TetrisForm());
        }
    }
}
