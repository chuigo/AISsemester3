using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using ViewModel;

namespace WpfApp1
{
    public class ViewManager
    {
        private readonly VMManager vMManager;
        private readonly Dictionary<ViewModel.ViewModel, BaseView> V_VM_Comparator = new();
        public ViewManager()
        {
            vMManager = new VMManager();
            vMManager.ViewModelReady += OnViewModelReady;
        }
        /// <summary>
        /// Запускает вьюменеджер
        /// </summary>
        public void Start()
        {
            vMManager.Start();
        }
        /// <summary>
        /// Создает окно для вьюмодели
        /// </summary>
        /// <param name="viewModel">вьюмодель</param>
        /// <returns></returns>
        /// <exception cref="Exception">ошибка</exception>
        private static BaseView CreateWindowForVM(ViewModel.ViewModel viewModel)
        {
            switch (viewModel)
            {
                case MainViewModel: return new MainWindow();
                case AddViewModel: return new AddMinionWindow();
                case UpdateViewModel: return new UpdateMinionWindow();
                default: throw new Exception("Неизвестная VM");
            }

        }
        /// <summary>
        /// Открывает вью в зависимости от вьюмодели и добавляет ее в словарь если не существует
        /// </summary>
        /// <param name="viewModel">вьюмодель</param>
        private void OnViewModelReady(ViewModel.ViewModel viewModel)
        {
            BaseView window;
            if (V_VM_Comparator.TryGetValue(viewModel, out var existingWindow))
            {
                window = existingWindow;
            }
            else
            {
                window = CreateWindowForVM(viewModel);
                V_VM_Comparator.Add(viewModel, window);
            }
            window.DataContext = viewModel;
            viewModel.CloseRequested += () => window.Close();
            viewModel.CloseRequested += () =>V_VM_Comparator.Remove(viewModel);
            window.ShowDialog();
        }
    }
}
