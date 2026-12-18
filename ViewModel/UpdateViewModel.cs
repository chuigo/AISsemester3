using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Shared;

namespace ViewModel
{
    public class UpdateViewModel : ViewModel
    {
        private readonly IModel _model;
        private readonly VMManager _vmManager;
        private readonly MinionDTO _minion;

        private string _errormessage = "";
        public string ErrorMessage
        {
            get => _errormessage;
            set { _errormessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
        }
        public string Name
        {
            get => _minion.Name;
            set
            {
                _minion.Name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public int Height
        {
            get => _minion.Height;
            set
            {
                _minion.Height = value;
                OnPropertyChanged(nameof(Height));
            }
        }
        private bool _isOneEyeChecked;
        public bool IsOneEyeChecked
        {
            get => _isOneEyeChecked;
            set
            {
                _isOneEyeChecked = value;
                OnPropertyChanged(nameof(IsOneEyeChecked));
                if (value) _isTwoEyesChecked = false;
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
                if (value) _isOneEyeChecked = false;
            }
        }
        public ICommand SaveCommand { get; }

        public UpdateViewModel(IModel model, VMManager vmManager, MinionDTO minion)
        {
            _model = model;
            _vmManager = vmManager;
            _minion = minion;
            _isTwoEyesChecked = minion.HasTwoEyes;
            _isOneEyeChecked = !minion.HasTwoEyes;

            SaveCommand = new RelayCommand(OnSave);
        }

        /// <summary>
        /// Обновляет модель при сохранении
        /// </summary>
        private void OnSave()
        {
            try
            {
                bool hasTwoEyes = _isTwoEyesChecked;
                _model.UpdateMinion(_minion.ID, Name, Height, hasTwoEyes);
                _model.CompleteUpdate(_minion.ID);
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

