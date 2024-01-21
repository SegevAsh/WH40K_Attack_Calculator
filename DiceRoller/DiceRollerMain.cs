using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiceRoller
{
    internal static class DiceRollerMain
    {
        // The main entry point for the application.
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            RandomNumberGenerator.Initialise();
            Database.InitialiseDatabase();
            Application.Run(new MainAttackCalculator());
        }
    }
}
