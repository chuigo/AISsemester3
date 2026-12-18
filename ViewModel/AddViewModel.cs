using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Shared;

namespace ViewModel
{
    public class AddViewModel : ViewModel
    {
        private readonly IModel _model;
        private readonly VMManager _vmManager;
        private string _errormessage = "";
        public string ErrorMessage
        {
            get => _errormessage;
            set { _errormessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
        }
        private string _name = "";
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        private int _height = 120;
        public int Height
        {
            get => _height;
            set { _height = value; OnPropertyChanged(nameof(Height)); }
        }

        private bool _isOneEyeChecked;
        public bool IsOneEyeChecked
        {
            get => _isOneEyeChecked;
            set
            {
                _isOneEyeChecked = value;
                OnPropertyChanged(nameof(IsOneEyeChecked));
            }
        }

        private bool _isTwoEyesChecked;
        public bool IsTwoEyesChecked
        {
            get => _isTwoEyesChecked;
            set
            {
                _isTwoEyesChecked = value;
                OnPropertyChanged(nameof(IsTwoEyesChecked));
            }
        }
        public ICommand SaveCommand { get; }

        public AddViewModel(IModel model, VMManager vmManager)
        {
            _model = model;
            _vmManager = vmManager;
            SaveCommand = new RelayCommand(OnSave);
            _isOneEyeChecked = true;
        }
        /// <summary>
        /// Обновляет модель при сохранении
        /// </summary>
        private void OnSave()
        {
            try
            {
                bool hasTwoEyes = IsTwoEyesChecked;
                _model.AddMinion(Name, Height, hasTwoEyes);
                _model.CompleteCreate();
                ErrorMessage = "";
                RequestClose();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }
    }
}

