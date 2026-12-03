using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using BuisnessLogic.Game;
using Model;
using Shared;

namespace BuisnessLogic
{
    public class ModelFacade : IModel
    {
        private readonly ILogic _logic;
        private readonly IGameSession _gameSession;
        public event Action<GameEventArgs> DataChanged;

        public ModelFacade(ILogic logic, IGameSession gameSession)
        {
            _logic = logic;
            _gameSession = gameSession;
        }

        public void AddMinion(string name, int height, bool twoEyes)
        {
            _logic.AddMinion(name, height, twoEyes);
            DataChanged?.Invoke(new GameEventArgs(GetAllMinions(), _gameSession.GruText));
        }

        public void RemoveMinion(int id)
        {
            if (_logic.GetMinionByID(id) == null)
            {
                return;
            }
            _logic.RemoveMinion(id);
            DataChanged?.Invoke(new GameEventArgs(GetAllMinions(), _gameSession.GruText));
        }

        public void UpdateMinion(int id, string name, int height, bool twoEyes)
        {
            if (_logic.GetMinionByID(id) == null)
            {
                return;
            }
            _logic.UpdateMinion(id, name, height, twoEyes);
            DataChanged?.Invoke(new GameEventArgs(GetAllMinions(), _gameSession.GruText));
        }

        public MinionDTO GetMinionById(int id)
        {
            if (_logic.GetMinionByID(id) == null)
            {
                return null;
            }
            return MapToDTO(_logic.GetMinionByID(id));
        }
        public List<MinionDTO> GetAllMinions()
        {
            return _logic.GetALlMinions().Select(MapToDTO).ToList();
        }

        public List<MinionDTO> SearchByName(string name)
        {
            return _logic.SearchByName(name).Select(MapToDTO).ToList();
        }

        public List<MinionDTO> GroupByHeight(int groupingIndex)
        {
            var dictionary = _logic.GroupByHeight();
            var keys = dictionary.Keys.ToList();
            string key = keys[groupingIndex - 1];
            return dictionary[key].Select(MapToDTO).ToList();
        }

        public string GetGruText() => _gameSession.GruText;

        public bool CanDelete(int id) => _gameSession.CanDelete(id);

        public bool CanSend(int groupingIndex)
        {
            var dictionary = _logic.GroupByHeight();
            var keys = dictionary.Keys.ToList();
            if (groupingIndex < 1 || groupingIndex > keys.Count)
                return false;
            string key = keys[groupingIndex - 1];
            return _gameSession.CanSend(key);
        }

        public void CompleteCreate()
        {
            _gameSession.CompleteCreate();
            DataChanged?.Invoke(new GameEventArgs(GetAllMinions(), _gameSession.GruText));
        }
        public void CompleteImposter(int id)
        {
            _gameSession.CompleteImposter(id);
            DataChanged?.Invoke(new GameEventArgs(GetAllMinions(), _gameSession.GruText));
        }
        public void CompleteUpdate(int id)
        {
            _gameSession.CompleteUpdate(id);
            DataChanged?.Invoke(new GameEventArgs(GetAllMinions(), _gameSession.GruText));
        }
        public void CompleteSend()
        {
            _gameSession.CompleteSend();
            DataChanged?.Invoke(new GameEventArgs(GetAllMinions(), _gameSession.GruText));
        }
        public int? GetImposterId() => _gameSession.ImposterID;
        /// <summary>
        /// сопоставляет параметры миьнона и миньона dto
        /// </summary>
        /// <param name="minion">миньон</param>
        /// <returns>миньон dto</returns>
        private MinionDTO MapToDTO(Minion minion)
        {
            return new MinionDTO
            {
                ID = minion.ID,
                Name = minion.Name,
                Height = minion.Height,
                HasTwoEyes = minion.HasTwoEyes
            };
        }
        public BodyType GetBodyType(int height)
        {
            for (int i = 0; i < HeightCategories.categories.Count; i++)
            {
                if (HeightCategories.categories[i].IsMatch(height))
                    return (BodyType)(i + 1);
            }
            throw new ArgumentOutOfRangeException(nameof(height), "Рост не попадает ни в одну категорию");
        }
    }
}
