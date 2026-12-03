using System;
using BuisnessLogic;
using ConsoleApp1;
using Ninject;
using Presenter;
using Shared;
using BuisnessLogic.Game;
using WinFormsApp;

namespace AppRunner
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            IKernel kernel = new StandardKernel(new DapperConfigModule());
            var logic = kernel.Get<ILogic>();
            var gameSession = kernel.Get<IGameSession>();
            var model = kernel.Get<IModel>();

            Console.WriteLine("1. Консоль\n2. Винформы");
            var choice = Console.ReadLine();

            if (choice == "1")
            {
                var view = new ConsoleView();
                var presenter = new MainPresenter(view, model);
                Console.Clear();
                view.RenderScreen();
            }
            else
            {
                ImageSelector imageselector = new ImageSelector();
                ImageRender imagerender = new ImageRender(imageselector);
                var view = new MainForm(imagerender);
                var mainPresenter = new MainPresenter(view, model);
                Starter.StartForm(view);
            }
        }
    }
}