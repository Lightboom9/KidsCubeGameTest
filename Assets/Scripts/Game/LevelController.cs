using KCGT.Core;
using KCGT.Core.Rulesets;
using KCGT.Data;
using KCGT.Data.Descriptions;
using KCGT.DependencyInjection;
using KCGT.Presenters.UI;
using UnityEngine;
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
        private enum CubeAdditionResult
        {
            OK, Error_Miss, Error_MaxHeightReached, Error_RulesetViolation
        }

        public const float CubeSideHeight = 178f;

        private readonly GameController _gameController;

        private readonly GameData _gameData = Injector.Inject<GameData>();
        private readonly GameCore _gameCore = Injector.Inject<GameCore>();
        private readonly DataStorage _dataStorage = Injector.Inject<DataStorage>();

        private CubeTowerModel _currentTowerModel;
        private LevelDescription _currentLevelDescription;
        private Ruleset _currentLevelRuleset;

        public MainLevelUIPresenter mainLevelUIPresenter { get; private set; }

        public BuildZonePresenter buildZonePresenter { get; private set; }

        public ActionCubesPresenter actionCubesPresenter { get; private set; }

        public int nextRemovedCubeIndex { get; set; } = -1;

        public LevelController(GameController gameController)
        {
            _gameController = gameController;
        }

        public void LoadLevel(string levelName)
        {
            _currentLevelDescription = _gameData.levelDescriptions[levelName];

            _currentTowerModel = _gameCore.cubeTowerModelOnLevel[levelName];

            _currentLevelRuleset = _gameCore.rulesetFactory.CreateRuleset(
                _currentLevelDescription.Ruleset,
                _currentTowerModel);

            mainLevelUIPresenter = new(_currentLevelDescription);
            buildZonePresenter = new(_currentTowerModel);
            actionCubesPresenter = new();
        }

        public void OnCubeDraggedToBuildZone(CubeDescription cubeDescription, PointerEventData ped)
        {
            var result = CanAddCube(cubeDescription.Cube, ped.position);
            if (result is not CubeAdditionResult.OK)
            {
                switch (result)
                {
                    case CubeAdditionResult.Error_Miss:
                        _gameController.hints.ShowHintTerm("hint.build_zone_miss.text");
                        break;
                    case CubeAdditionResult.Error_RulesetViolation:
                        _gameController.hints.ShowHintTerm("hint.ruleset_violation.text");
                        break;
                    case CubeAdditionResult.Error_MaxHeightReached:
                        _gameController.hints.ShowHintTerm("hint.max_height_reached.text");
                        break;
                }

                actionCubesPresenter.playBuildMissAnimation.OnNext((cubeDescription.CubeSprite, ped.position));

                return;
            }

            if (_currentTowerModel.currentCubes.Count == 0)
            {
                _currentTowerModel.towerOriginPosition = ped.position;
            }

            _currentTowerModel.AddCube(cubeDescription.Cube);

            _gameController.hints.ShowHintTerm("success.cube_added.text");

            // В идеале ручное сохранение данных, т.к. OnApplicationQuit на андроиде
            // может срабатывать не всегда.
            _dataStorage.SaveData();
        }

        public void OnCubeDraggedToHole()
        {
            if (nextRemovedCubeIndex < 0)
            {
                return;
            }

            _currentTowerModel.RemoveCube(nextRemovedCubeIndex);

            nextRemovedCubeIndex = -1;

            _gameController.hints.ShowHintTerm("success.cube_removed.text");

            _dataStorage.SaveData();
        }

        private CubeAdditionResult CanAddCube(CubeType cubeType, Vector2 position)
        {
            if (!_currentLevelRuleset.CanAddCube(cubeType))
            {
                return CubeAdditionResult.Error_RulesetViolation;
            }

            if (_currentTowerModel.currentCubes.Count > 0)
            {
                var minX = _currentTowerModel.towerOriginPosition.x - CubeSideHeight * 2.25f;
                var maxX = _currentTowerModel.towerOriginPosition.x + CubeSideHeight * 2.25f;
                var minY = _currentTowerModel.towerOriginPosition.y +
                           (_currentTowerModel.currentCubes.Count - 1) * CubeSideHeight + CubeSideHeight * 0.5f;

                if (minY + CubeSideHeight * 0.5f > Screen.height)
                {
                    return CubeAdditionResult.Error_MaxHeightReached;
                }

                if (position.x < minX || position.x > maxX || position.y < minY)
                {
                    return CubeAdditionResult.Error_Miss;
                }
            }

            return CubeAdditionResult.OK;
        }
    }
}