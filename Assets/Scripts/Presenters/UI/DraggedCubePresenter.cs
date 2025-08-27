using KCGT.DependencyInjection;
using KCGT.Game;
using UniRx;
using UnityEngine;

namespace KCGT.Presenters.UI
{
    public class DraggedCubePresenter : BasePresenter
    {
        private readonly GameController _gameController = Injector.Inject<GameController>();

        public Subject<Sprite> cubeSpriteChanged { get; } = new();
        public Subject<bool> visibilityChanged { get; } = new();
        public Subject<Vector3> positionChanged { get; } = new();

        public DraggedCubePresenter()
        {
            Bind(_gameController.drag.draggedCubeSpriteChanged, cubeSpriteChanged);
            Bind(_gameController.drag.draggedCubeVisibilityChanged, visibilityChanged);
            Bind(_gameController.drag.draggedCubePositionChanged, positionChanged);
        }
    }
}