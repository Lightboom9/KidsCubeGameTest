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

        private List<TowerCubePresenter> _towerCubePresenters = new();

        public Subject<TowerCubePresenter> cubePresenterAdded { get; } = new();
        public Subject<TowerCubePresenter> cubePresenterRemoved { get; } = new();

        public BuildZonePresenter(CubeTowerModel cubeTowerModel)
        {
            _cubeTowerModel = cubeTowerModel;

            Bind(cubeTowerModel.cubeAdded, OnCubeAdded);
            Bind(cubeTowerModel.cubeRemoved, OnCubeRemoved);
        }

        protected override void OnAttached()
        {
            base.OnAttached();

            // Не лучшее решение, костыльное. Обсуловлено оно тем что, в идеале, была бы коллекция кубов
            // в CubeTowerModel. Но коллекций и нодов тут нет.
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
            var presenter = new TowerCubePresenter();
            _towerCubePresenters.Add(presenter);

            cubePresenterAdded.OnNext(presenter);

            var info = addedCubeInfo.Item2;
            presenter.visibilityChanged.OnNext(true);
            presenter.cubeSpriteChanged.OnNext(_gameData.cubeDescriptions[info.Cube].CubeSprite);
            presenter.positionChanged.OnNext((
                _cubeTowerModel.towerOriginPosition,
                info.XPercentageOffset,
                addedCubeInfo.Item1));

            return presenter;
        }

        private void OnCubeAdded((int, CubeTowerModel.TowerCubeInfo) addedCubeInfo)
        {
            var presenter = AddCubePresenter(addedCubeInfo);

            if (_cubeTowerModel.currentCubes.Count > 1)
            {
                presenter.playAnimation.OnNext(_gameController.drag.lastDragEndPosition);
            }
        }

        private void OnCubeRemoved(int index)
        {
            cubePresenterRemoved.OnNext(_towerCubePresenters[index]);

            _towerCubePresenters.RemoveAt(index);
        }
    }
}