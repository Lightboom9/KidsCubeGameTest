using KCGT.Data.Descriptions;
using KCGT.DependencyInjection;
using KCGT.Game;

namespace KCGT.Presenters.UI
{
    public class MainLevelUIPresenter : BasePresenter
    {
        private readonly GameController _gameController = Injector.Inject<GameController>();

        public CubeScrollPresenter cubeScrollPresenter { get; }
        public DraggedCubePresenter draggedCubePresenter { get; }
        public BuildZonePresenter buildZonePresenter { get; }
        public ActionCubesPresenter actionCubesPresenter { get; }
        public CubeHolePresenter cubeHolePresenter { get; }
        public HintTextPresenter hintTextPresenter { get; }

        public MainLevelUIPresenter(LevelDescription levelDescription)
        {
            cubeScrollPresenter = new(levelDescription.AvailableCubes);
            draggedCubePresenter = new();
            buildZonePresenter = new(_gameController.levels.currentTowerModel);
            actionCubesPresenter = new();
            cubeHolePresenter = new();
            hintTextPresenter = new();
        }
    }
}