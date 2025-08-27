using KCGT.Data;
using KCGT.DependencyInjection;
using KCGT.Game;

namespace KCGT.Presenters.UI
{
    public class CubeScrollPresenter : BasePresenter
    {
        private readonly GameData _gameData = Injector.Inject<GameData>();

        public CubeScrollElementPresenter[] cubePresenters { get; }

        public CubeScrollPresenter(CubeType[] availableCubes)
        {
            cubePresenters = new CubeScrollElementPresenter[availableCubes.Length];
            for (var i = 0; i < availableCubes.Length; i++)
            {
                cubePresenters[i] = new(_gameData.cubeDescriptions[availableCubes[i]]);
            }
        }
    }
}