using System;
using System.Collections.Generic;
using System.Text;
using BuisnessLogic.Game;
using DataAccessLayer;
using Model;
using Ninject.Modules;

namespace BuisnessLogic
{

    public class DapperConfigModule : NinjectModule
    {
        private const string connectionstring = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\belog\source\repos\AISsemester\DataAccessLayer\Database1.mdf;Integrated Security=True";
        public override void Load()
        {
           Bind<IRepository<Minion>>().To<DapperRepository<Minion>>().InSingletonScope().WithConstructorArgument("connectionstring", connectionstring);
            Bind<IBuisnessFunctionLogic>().To<BFLogic>().InSingletonScope();
            Bind<ILogic>().To<Logic>().InSingletonScope();

            Bind<IGameSession>().To<GameSession>().InSingletonScope();
            Bind<IGameTask>().To<CreateTask>();
            Bind<IGameTask>().To<SendTask>();
            Bind<IGameTask>().To<FindImpostorTask>();
            Bind<IGameTask>().To<UpdateTask>();

        }
    }
}
