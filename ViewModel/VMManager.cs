using System;
using System.Collections.Generic;
using System.Text;
using Shared;
using BuisnessLogic;
using Ninject;

namespace ViewModel
{
    public class VMManager
    {
        private readonly IModel _model;
        public event Action<ViewModel> ViewModelReady;

        public VMManager()
        {
            IKernel kernel = new StandardKernel(new DapperConfigModule());
            var model = kernel.Get<IModel>();
            _model = model;
        }

        public void Start()
        {
            var mainVm = new MainViewModel(_model, this);
            ViewModelReady?.Invoke(mainVm);
        }

        public void CreateAddViewModel()
        {
            var addVm = new AddViewModel(_model, this);
            ViewModelReady?.Invoke(addVm);
        }
        public void CreateUpdateViewModel(MinionDTO minion)
        {
            var updateVm = new UpdateViewModel(_model, this, minion);
            ViewModelReady?.Invoke(updateVm);
        }

    }
}
