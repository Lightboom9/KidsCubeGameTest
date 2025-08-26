using System.Collections.Generic;
using KCGT.Core;
using KCGT.Data;
using KCGT.DependencyInjection;
using KCGT.Game;
using UniRx;

namespace KCGT.Presenters.UI
{
    /// <summary>
    /// Презентер для зоны строительства башни кубов, отвечающий за
    /// непосредственно строительство, и за перетаскивание кубов в него.
    /// </summary>
    public class BuildZonePresenter : BasePresenter
    {
        private readonly GameData _gameData = Injector.Inject<GameData>();
        private readonly GameController _gameController = Injector.Inject<GameController>();

        private CubeTowerModel _cubeTowerModel;

        public List<TowerCubePresenter> towerCubePresenters { get; } = new();

        public Subject<TowerCubePresenter> cubePresenterAdded { get; } = new();
        public Subject<TowerCubePresenter> cubePresenterRemoved { get; } = new();

        public BuildZonePresenter(CubeTowerModel cubeTowerModel)
        {
            _cubeTowerModel = cubeTowerModel;

            Bind(cubeTowerModel.cubeAdded, OnCubeAdded);
            Bind(cubeTowerModel.cubeRemoved, OnCubeRemoved);

            for (var i = 0; i < _cubeTowerModel.currentCubes.Count; i++)
            {
                AddCubePresenter((i, _cubeTowerModel.currentCubes[i]));
            }
        }

        public void OnPointerEnter()
        {
            _gameController.drag.OnBuildZonePointerEnter();
        }

        public void OnPointerExit()
        {
            _gameController.drag.OnBuildZonePointerExit();
        }

        private TowerCubePresenter AddCubePresenter((int, CubeTowerModel.TowerCubeInfo) addedCubeInfo)
        {
            var info = addedCubeInfo.Item2;
            var presenter = new TowerCubePresenter(_gameData.cubeDescriptions[info.Cube])
            {
                isVisible = true,
                cubeSprite = _gameData.cubeDescriptions[info.Cube].CubeSprite,
                basePosition = _cubeTowerModel.towerOriginPosition,
                xPercentageOffset = info.XPercentageOffset,
                ySidesOffset = addedCubeInfo.Item1
            };
            towerCubePresenters.Add(presenter);

            cubePresenterAdded.OnNext(presenter);

            // Приходится выкручиваться т.к. этот презентер сам по себе ничего не представляет...
            Bind(presenter.dragFinished,
                _ => _gameController.levels.nextRemovedCubeIndex = towerCubePresenters.IndexOf(presenter));

            return presenter;
        }

        private void OnCubeAdded((int, CubeTowerModel.TowerCubeInfo) addedCubeInfo)
        {
            var presenter = AddCubePresenter(addedCubeInfo);

            if (_cubeTowerModel.currentCubes.Count > 1)
            {
                presenter.playCreateAnimation.OnNext(_gameController.drag.lastDragEndPosition);
            }
        }

        private void OnCubeRemoved(int index)
        {
            var removedPresenter = towerCubePresenters[index];
            removedPresenter.isVisible = false;
            removedPresenter.changed.OnNext(Unit.Default);

            cubePresenterRemoved.OnNext(removedPresenter);

            towerCubePresenters.RemoveAt(index);

            for (int i = index; i < towerCubePresenters.Count; i++)
            {
                var presenter = towerCubePresenters[i];
                presenter.ySidesOffset--;
                presenter.changed.OnNext(Unit.Default);
                presenter.playSlideDownAnimation.OnNext(Unit.Default);
            }
        }
    }
}