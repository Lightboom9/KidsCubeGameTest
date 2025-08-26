using System.Collections.Generic;
using KCGT.Data;
using KCGT.DependencyInjection;

namespace KCGT.Core
{
    /// <summary>
    /// Точка доступа к моделям и фабрикам игры. Сейчас только для кубиков в башне, в дальнейшем
    /// могли бы быть и другие данные, вроде очков, заданий, достижений и прочего.
    /// Некоторые данные в моделях могут сериализоваться для сохранения.
    ///
    /// Система моделей крайне проста, тут отсутвует какая-либо иерархия, модели не
    /// представляют из себя систему нодов. В более сложном проекте такая система была
    /// бы нужна, но тут вероятно можно обойтись и без неё. Тем более в тестовом задании.
    /// </summary>
    public class GameCore
    {
        private readonly GameData _gameData = Injector.Inject<GameData>();
        private readonly DataStorage _dataStorage = Injector.Inject<DataStorage>();

        // Например, в идеале, это была бы отдельная модель-коллекция.
        public Dictionary<string, CubeTowerModel> cubeTowerModelOnLevel { get; } = new();

        public RulesetFactory rulesetFactory { get; } = new();

        public GameCore()
        {
            foreach (var levelId in _gameData.levelDescriptions.Keys)
            {
                AddCubeTowerModel(levelId);
            }
        }

        private void AddCubeTowerModel(string levelId)
        {
            cubeTowerModelOnLevel.Add(levelId, RegisterModel($"{levelId}_cube_tower", new CubeTowerModel()));
        }

        private T RegisterModel<T>(string id, T model) where T : Model
        {
            _dataStorage.savedModels.Add(id, model);

            return model;
        }
    }
}