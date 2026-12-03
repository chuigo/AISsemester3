using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public enum BodyType
    {
        Short = 1,
        Medium = 2,
        High = 3
    }

    public interface IModel
    {
        /// <summary>
        /// сообщает об изменении списка миньонов и текста грю
        /// </summary>
        public event Action<GameEventArgs> DataChanged;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="height"></param>
        /// <returns></returns>
        BodyType GetBodyType(int height);
        /// <summary>
        /// Добавляет миньона с выбранными параметрами в хранилище
        /// </summary>
        /// <param name="name">имя</param>
        /// <param name="height">рост</param>
        /// <param name="twoEyes">2 глаза или нет</param>
        public void AddMinion(string name, int height, bool twoEyes);
        /// <summary>
        /// Обновляет миньона с выбранными параметрами в хранилище
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="name">имя</param>
        /// <param name="height">рост</param>
        /// <param name="twoEyes">2 глаза или нет </param>
        public void UpdateMinion(int id, string name, int height, bool twoEyes);
        /// <summary>
        /// удаляет миньона из хранилища
        /// </summary>
        /// <param name="id"></param>
        public void RemoveMinion(int id);
        /// <summary>
        /// Возвращает dto миньона с выбранным id
        /// </summary>
        /// <param name="id">id</param>
        /// <returns>dto миньон</returns>
        public MinionDTO GetMinionById(int id);
        /// <summary>
        /// Возвращает список dto миньонов
        /// </summary>
        /// <returns>список dto миньонов</returns>
        public List<MinionDTO> GetAllMinions();
        /// <summary>
        /// Возвращает список dto миньонов с совпадающим именем со строкой
        /// </summary>
        /// <param name="name">строка</param>
        /// <returns>список dto миньнов</returns>
        public List<MinionDTO> SearchByName(string name);
        /// <summary>
        /// Возвращает список dto миньонов с выбранной категорией роста
        /// </summary>
        /// <param name="groupingIndex">индекс группы категории</param>
        /// <returns>список dto миньонов</returns>
        public List<MinionDTO> GroupByHeight(int groupingIndex);
        /// <summary>
        /// Возвращает текст грю
        /// </summary>
        /// <returns>текст грю</returns>
        public string GetGruText();
        /// <summary>
        /// Вовзращает можно ли удалить выбранного миньона
        /// </summary>
        /// <param name="id">id</param>
        /// <returns>можно ли удалить</returns>
        public bool CanDelete(int id); 
        /// <summary>
        /// Возвращает можно ли отправить на задание миньонов с данной категорикй
        /// </summary>
        /// <param name="groupingIndex">индекс категории</param>
        /// <returns>можно ли отправить</returns>
        public bool CanSend(int groupingIndex);
        /// <summary>
        /// Завершает задание с добавлением
        /// </summary>
        public void CompleteCreate();
        /// <summary>
        /// Завершает задание с удалением миньона 
        /// </summary>
        /// <param name="id">id</param>
        public void CompleteImposter(int id);
        /// <summary>
        /// Завершает задание с изменением миньона
        /// </summary>
        /// <param name="id">id</param>
        public void CompleteUpdate(int id);
        /// <summary>
        /// заверщает задание по отправке
        /// </summary>
        public void CompleteSend();
        /// <summary>
        /// Возвращает id импостера, если он существует 
        /// </summary>
        /// <returns>id или null</returns>
        public int? GetImposterId();

    }
}
