using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace ViewModel
{
    public class ViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// событие для обновления wpf биндингов
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// вызывает событие изменения свойства 
        /// </summary>
        /// <param name="propertyName">имя свойства</param>
        protected void OnPropertyChanged(string? propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// событие для запроса закрытия
        /// </summary>
        public event Action? CloseRequested;

        /// <summary>
        /// вызывает событие для закрытия
        /// </summary>
        protected void RequestClose()
        {
            CloseRequested?.Invoke();
        }
    }
}
