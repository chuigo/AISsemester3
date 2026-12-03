using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Shared;

namespace Presenter
{
    public class AddPresenter
    {
        private readonly IAddView _view;
        private readonly IModel _model;
        private bool _saved;

        public AddPresenter(IAddView view, IModel model)
        {
            _view = view;
            _model = model;
            _view.InputChanged += OnInputChanged;
            _view.SaveClicked += OnAddConfirmed;
        }
        /// <summary>
        /// Запускает вью добавления и отписывается от событий после закрытия
        /// </summary>
        /// <returns>bool сохранены нли значения</returns>
        public bool ShowDialog()
        {
            _saved = false;
            try
            {
                _view.RunView();
            }
            finally
            {
                _view.InputChanged -= OnInputChanged;
                _view.SaveClicked -= OnAddConfirmed;
            }
            return _saved;
        }

        /// <summary>
        /// Запрашивает у модели категорию роста по введенным параметрам и просит вью отрисовать миньона
        /// </summary>
        /// <param name="e">eventargs с height и hastwoeyes</param>
        private void OnInputChanged(MinionEventArgs e)
        {
            var bodyType = _model.GetBodyType(e.Height.Value);
            _view.ShowPreview(bodyType, e.HasTwoEyes.Value);
        }

        /// <summary>
        /// Запрашивает у модели добавление миньона и завершение задания и закрывает вью с добавлением
        /// </summary>
        /// <param name="e">minioneventargs с name, height, hastwoeyes</param>
        private void OnAddConfirmed(MinionEventArgs e)
        {
            try
            {
                _model.AddMinion(e.Name, e.Height.Value, e.HasTwoEyes.Value);

                _model.CompleteCreate();
                _saved = true;
                _view.CloseView("Миньон успешно создан!");
            }
            catch (Exception ex)
            {
                _view.ShowError(ex.Message);
            }
        }
    }
}
