using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BuisnessLogic;
using BuisnessLogic.Game;
using Model;
using Ninject;

namespace WinFormsApp
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            IKernel ninjectKernel = new StandardKernel(new DapperConfigModule());
            ILogic logic = ninjectKernel.Get<Logic>();
            IGameSession gameSession = ninjectKernel.Get<GameSession>();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm(logic, gameSession));
        }
    }
}
