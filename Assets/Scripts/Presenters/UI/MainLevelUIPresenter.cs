using KCGT.Data;
using KCGT.Data.Descriptions;
using KCGT.DependencyInjection;
using KCGT.Game;

namespace KCGT.Presenters.UI
{
    public class MainLevelUIPresenter : BasePresenter
    {
        private readonly GameData _gameData = Injector.Inject<GameData>();
        private readonly GameController _gameController = Injector.Inject<GameController>();

        public CubeScrollElementPresenter[] cubePresenters { get; }

        public DraggedCubePresenter draggedCubePresenter => _gameController.drag.draggedCubePresenter;

        public MainLevelUIPresenter(LevelDescription levelDescription)
        {
            cubePresenters = new CubeScrollElementPresenter[levelDescription.AvailableCubes.Length];
            for (var i = 0; i < levelDescription.AvailableCubes.Length; i++)
            {
                cubePresenters[i] = new(_gameData.cubeDescriptions[levelDescription.AvailableCubes[i]]);
            }
        }
    }
}