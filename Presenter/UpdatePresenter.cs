using System;
using System.Collections.Generic;
using System.Text;
using Shared;

namespace Presenter
{
    public class UpdatePresenter
    {
        private readonly IUpdateView _view;
        private readonly IModel _model;
        private bool _saved;
        private readonly int _id;
        public UpdatePresenter(IUpdateView view, IModel model, int id)
        {
            _view = view;
            _model = model;
            _id = id;

            var minion = _model.GetAllMinions().FirstOrDefault(m => m.ID == id);
            if (minion != null)
                _view.SetMinion(minion);
            _view.InputChanged += OnInputChanged;
            _view.SaveClicked += OnUpdateConfirmed;
        }
        /// <summary>
        /// Запускает вью изменения и отписывается от событий после закрытия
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
                _view.SaveClicked -= OnUpdateConfirmed;
            }
            ;
            return _saved;
        }
        /// <summary>
        /// Запрашивает у модели категорию роста по введенным параметрам и просит вью отрисовать миньона
        /// </summary>
        /// <param name="e">eventargs с height и hastwoeyes</param>
        private void OnInputChanged(MinionEventArgs e)
        {
            var bodyType = _model.GetBodyType(e.Height.Value);
            _view.ShowPreview(bodyType,e.HasTwoEyes.Value);
        }
        /// <summary>
        /// Запрашивает у модели изменение миньона и завершение задания и закрывает вью с изменением
        /// </summary>
        /// <param name="e">minioneventargs с name, height, hastwoeyes</param>
        private void OnUpdateConfirmed(MinionEventArgs e)
        {
            try
            {
                _model.UpdateMinion(_id, e.Name, e.Height.Value, e.HasTwoEyes.Value);
                _model.CompleteUpdate(_id);
                _view.CloseView("Миньон успешно изменен!");
            }
            catch (Exception ex)
            {
                
                _view.ShowError(ex.Message);
            }
        }

    }
}
