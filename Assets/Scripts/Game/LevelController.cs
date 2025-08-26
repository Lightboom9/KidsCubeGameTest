using KCGT.Core;
using KCGT.Data;
using KCGT.Data.Descriptions;
using KCGT.DependencyInjection;
using KCGT.Presenters.UI;
using UnityEngine.EventSystems;

namespace KCGT.Game
{
    /// <summary>
    /// Класс контролирует уровни игры, в особенности текущий уровень. Сейчас он заведует UI
    /// уровня и его правилами, в дальнейшем он бы также отвечал за "победу", смену уровней
    /// и прочее связаное с уровнями.
    /// </summary>
    public class LevelController
    {
        private readonly GameData _gameData = Injector.Inject<GameData>();
        private readonly GameCore _gameCore = Injector.Inject<GameCore>();
        private readonly DataStorage _dataStorage = Injector.Inject<DataStorage>();

        private CubeTowerModel _currentTowerModel;
        private LevelDescription _currentLevelDescription;

        public MainLevelUIPresenter mainLevelUIPresenter { get; private set; }

        public BuildZonePresenter buildZonePresenter { get; private set; }

        public void LoadLevel(string levelName)
        {
            _currentLevelDescription = _gameData.levelDescriptions[levelName];

            _currentTowerModel = _gameCore.cubeTowerModelOnLevel[levelName];

            mainLevelUIPresenter = new(_currentLevelDescription);
            buildZonePresenter = new(_currentTowerModel);
        }

        public void OnCubeDraggedToBuildZone(CubeDescription cubeDescription, PointerEventData ped)
        {
            if (_currentTowerModel.currentCubes.Count == 0)
            {
                _currentTowerModel.towerOriginPosition = ped.position;
            }

            // TODO check for ruleset
            // TODO check for cube position
            // TODO check for maximum tower height

            _currentTowerModel.TryAddCube(cubeDescription.Cube);

            // В идеале ручное сохранение данных, т.к. OnApplicationQuit на андроиде
            // может срабатывать не всегда.
            _dataStorage.SaveData();
        }
    }
}