using Shared;

namespace Presenter
{
    public class MainPresenter
    {
        private readonly IView _view;
        private readonly IModel _model;
        private bool _awaitingSend;
        public MainPresenter(IView view, IModel model)
        {
            _model = model;
            _view = view;

            _view.AddMinionRequested += OnAddMinionRequested;
            _view.UpdateMinionClicked += OnUpdateMinionClicked;

            _view.GroupingSelected += OnGroupingCategorySelected;
            _view.StartGameClicked += OnStartClicked;
            _view.MinionSendClicked += OnSendClicked;
            _view.GetMinions += OnGetMinions;
            _view.DeleteMinionClicked += OnDeleteClicked;
            _view.SearchTextChanged += OnSearchTextChanged;

            _model.DataChanged += OnModelDataChanged;
        }
        /// <summary>
        /// Запускает функцию создания addview и создает презентер для нее
        /// </summary>
        private void OnAddMinionRequested()
        {
            IAddView view = _view.ShowAddView();
            var presenter = new AddPresenter(view, _model);
            presenter.ShowDialog();
        }
        /// <summary>
        /// Выводит список миньонов и запрашивает id для добавления
        /// </summary>
        private void OnUpdateMinionClicked()
        {
            var minions = _model.GetAllMinions();
            if (minions.Count == 0)
            {
                _view.ShowError("Список миньонов пуст!");
                return;
            }
            var id = _view.RequestMinionId(); 
            if (id is null)
                return;
            if (_model.GetMinionById(id.Value) == null)
            {
                _view.ShowError("Миньона с таким id не существует!");
                return;
            }

            IUpdateView view = _view.ShowUpdateView();
            var presenter = new UpdatePresenter(view, _model, id.Value);
            presenter.ShowDialog();
        }

        /// <summary>
        /// Инициализирует ui при запуске
        /// </summary>
        private void OnStartClicked()
        {
            _view.RefreshView(_model.GetGruText(), _model.GetAllMinions());
        }

        /// <summary>
        /// Передает view лист миньонов из model
        /// </summary>
        private void OnGetMinions()
        {
            _view.ShowMinions(_model.GetAllMinions());
        }

        /// <summary>
        /// обновляет ui при изменении данных в модели
        /// </summary>
        private void OnModelDataChanged(GameEventArgs e)
        {
            _view.RefreshView(e.grutext, e.minions);
        }

        /// <summary>
        /// В зависимости от введенного индекса выводит список миньонов с нужной группировкой
        /// </summary>
        /// <param name="e">groupingeventargs индекс категории</param>
        private void OnGroupingCategorySelected(GroupingEventArgs e)
        {
            if (e.GroupingIndex == 0)
            {
                _view.ShowMinions(_model.GetAllMinions());
                return;
            }
            var list = _model.GroupByHeight(e.GroupingIndex);
            bool canSend = _model.CanSend(e.GroupingIndex);

            _view.ShowMinions(list, canSend);
            _awaitingSend = canSend;
        }
        /// <summary>
        /// Отправляет миньона на задание если выбрана группировка
        /// </summary>
        /// <param name="e">minioneventargs id</param>
        private void OnSendClicked(MinionEventArgs e)
        {
            if (!_awaitingSend)
            {
                _view.ShowError("Сначала выберите группировку.");
                return;
            }

            _model.RemoveMinion(e.ID);
            _model.CompleteSend();
            _awaitingSend = false;
        }
        /// <summary>
        /// Проверяет список на наличие миньонов, просит вью запросить id, просит модель удалить миньона и выполнить задание
        /// </summary>
        private void OnDeleteClicked()
        {
            var minions = _model.GetAllMinions();
            if (minions.Count == 0)
            {
                _view.ShowError("Список миньонов пуст!");
                return;
            }
            var id = _view.RequestMinionId();
            if (id is null)
            {
                _view.ShowMinions(minions);
                id = _view.RequestMinionId();
            }
            if (id is null)
                return;
            try
            {
                if (!_model.CanDelete(id.Value))
                {
                    _view.ShowError("Этого миньона пока нельзя удалить");
                    return;
                }
                if (_model.GetMinionById(id.Value) == null)
                {
                    _view.ShowError("Миньона с таким id не существует!");
                }
                else
                {
                    _model.RemoveMinion(id.Value);
                    _model.CompleteImposter(id.Value);
                }
            }
            catch (Exception ex)
            {
                _view.ShowError(ex.Message);
            }
        }

        /// <summary>
        /// Просит вью обновить выведенный список с именами, взятый из модели
        /// </summary>
        /// <param name="searchText"></param>
        private void OnSearchTextChanged(string searchText)
        {
            _view.RenderSearchResults(_model.SearchByName(searchText), searchText);
        }
    }
}