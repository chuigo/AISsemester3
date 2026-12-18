using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;
using Shared;

namespace ViewModel
{
    public class MainViewModel : ViewModel
    {
        private IModel _model;
        private VMManager _vmmanager;

        public RelayCommand AddMinionCommand {  get;}
        public RelayCommand UpdateMinionCommand { get; }
        public RelayCommand DeleteMinionCommand { get; }
        public RelayCommand SendMinionCommand { get; }
        public ObservableCollection<MinionDTO> Minions { get; } = new();
        private MinionDTO _selectedMinion;
        public MinionDTO SelectedMinion
        {
            get => _selectedMinion;
            set
            {
                _selectedMinion = value;
                OnPropertyChanged(nameof(SelectedMinion));
            }
        }
        private string _errormessage = "";
        public string ErrorMessage
        {
            get => _errormessage;
            set { _errormessage = value; OnPropertyChanged(nameof(ErrorMessage)); }
        }
        private string _gruText;
        public string GruText
        {
            get => _gruText;
            set
            {
                _gruText = value;
                OnPropertyChanged(nameof(GruText));
            }
        }
        private bool _isShortChecked;
        public bool IsShortChecked
        {
            get => _isShortChecked;
            set
            {
                _isShortChecked = value;
                OnPropertyChanged(nameof(IsShortChecked));
                if (value)
                {
                    GroupMinions(1);
                }
            }
        }
        private bool _isHighChecked;
        public bool IsHighChecked
        {
            get => _isHighChecked;
            set
            {
                _isHighChecked = value;
                OnPropertyChanged(nameof(IsHighChecked));
                if (value)
                {
                    GroupMinions(3);
                }
            }
        }
        private bool _isResetChecked;
        public bool IsResetChecked
        {
            get => _isResetChecked;
            set
            {
                _isResetChecked = value;
                OnPropertyChanged(nameof(IsResetChecked));
                if (value)
                {
                    GroupMinions(0);
                }
            }
        }
        private bool _isMediumChecked;
        public bool IsMediumChecked
        {
            get => _isMediumChecked;
            set
            {
                _isMediumChecked = value;
                OnPropertyChanged(nameof(IsMediumChecked));
                if (value)
                {
                    GroupMinions(2);
                }
            }
        }
        private int _selectedIndex;
        public MainViewModel(IModel model, VMManager vMManager)
        {
            _model = model;
            _vmmanager = vMManager;

            _model.DataChanged += OnModelDataChanged;

            AddMinionCommand = new RelayCommand(OnAddMinion);
            UpdateMinionCommand = new RelayCommand(OnUpdateMinion);
            DeleteMinionCommand = new RelayCommand(OnDeleteMinion);
            SendMinionCommand = new RelayCommand(OnSendMinion);
            LoadData();
        }
        /// <summary>
        /// Отправляет миньона на задание
        /// </summary>
        private void OnSendMinion()
        {
            ErrorMessage = "";
            if (!_model.CanSend(_selectedIndex))
            {
                ErrorMessage = "Миньона пока нельзя отправить";
                return;
            }
            if (SelectedMinion == null)
            {
                ErrorMessage = "Не выбран миньон";
                return;
            }
            int id = SelectedMinion.ID;
            _model.RemoveMinion(id);
            _model.CompleteSend();
        }
        /// <summary>
        /// Удаляет миньона
        /// </summary>
        private void OnDeleteMinion()
        {
            ErrorMessage = "";
            if (SelectedMinion == null)
            {
                ErrorMessage = "Не выбран миньон";
                return;
            }
            if (!_model.CanDelete(SelectedMinion.ID))
            {
                ErrorMessage = "Этого миньона пока нельзя удалить";
                return;
            }
            int id = SelectedMinion.ID;
            _model.RemoveMinion(id);
            _model.CompleteImposter(id);
        }
        /// <summary>
        /// Загружает всю информацию при запуске
        /// </summary>
        private void LoadData()
        {
            GruText = _model.GetGruText();
            foreach (var m in _model.GetAllMinions())
                Minions.Add(m);
            IsResetChecked = true;
            _selectedIndex = 0;
        }
        /// <summary>
        /// Обращается к вьюменеджеру для открытия вм создания
        /// </summary>
        private void OnAddMinion()
        {
            ErrorMessage = "";
            _vmmanager.CreateAddViewModel();
        }
        /// <summary>
        /// Обращается к вьюменеджеру для открытия вм обновления
        /// </summary>
        private void OnUpdateMinion()
        {
            ErrorMessage = "";
            if (SelectedMinion == null)
            {
                ErrorMessage = "Не выбран миньон";
                return;
            }
            _vmmanager.CreateUpdateViewModel(SelectedMinion);
        }

        /// <summary>
        /// обновляет Minions 
        /// </summary>
        /// <param name="e">eventargs события</param>
        private void OnModelDataChanged(GameEventArgs e)
        {
            ErrorMessage = "";
            GruText = e.grutext;
            
            foreach (var m in e.minions)
                Minions.Add(m);
            
            IsResetChecked = true;
            SearchText = "";
        }

        /// <summary>
        /// Группирует миньонов по категории
        /// </summary>
        /// <param name="selectedgrouping">индекс группировки</param>
        private void GroupMinions(int selectedgrouping)
        {
            ErrorMessage = "";
            if (selectedgrouping == 0)
            {
                var all = _model.GetAllMinions();
                Minions.Clear();
                foreach (var m in all) Minions.Add(m);
                return;
            }
            var list = _model.GroupByHeight(selectedgrouping);
            Minions.Clear();
            _selectedIndex = selectedgrouping;
            foreach (var m in list) Minions.Add(m);
        }

        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                IsResetChecked = true;
                FilterMinions();
            }
        }

        /// <summary>
        /// Фильтрует миньонов по имени
        /// </summary>
        private void FilterMinions()
        {
            ErrorMessage = "";
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                Minions.Clear();
                foreach (var m in _model.GetAllMinions())
                    Minions.Add(m);
                return;
            }
            var found = _model.SearchByName(SearchText);
            Minions.Clear();
            foreach (var m in found)
                Minions.Add(m);
        }
    }
}
