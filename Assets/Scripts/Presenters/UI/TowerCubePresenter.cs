using KCGT.Data.Descriptions;
using KCGT.DependencyInjection;
using KCGT.Game;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;

namespace KCGT.Presenters.UI
{
    /// <summary>
    /// Самый проблематичный класс, т.к. на самом деле этому презентеру нечего
    /// презентовать. В идеале вместо одной модели CubeTowerModel была бы коллекция
    /// моделей кубов. Но увы.
    /// </summary>
    public class TowerCubePresenter : BasePresenter
    {
        private readonly Injector.Lazy<GameController> _lazyGameController = new();

        private readonly CubeDescription _cubeDescription;

        public bool isVisible { get; set; }
        public Sprite cubeSprite { get; set; }
        public Vector3 basePosition { get; set; }
        public float xPercentageOffset { get; set; }
        public int ySidesOffset { get; set; }

        public Subject<Unit> changed { get; } = new();
        // Позиция откуда должна быть анимация
        public Subject<Vector3> playCreateAnimation { get; } = new();
        public Subject<Unit> playSlideDownAnimation { get; } = new();

        public Subject<Unit> dragFinished { get; } = new();

        public TowerCubePresenter(CubeDescription cubeDescription)
        {
            _cubeDescription = cubeDescription;
        }

        public void OnCubeDragStarted(PointerEventData ped)
        {
            _lazyGameController.instance.drag.OnCubeDragStart(
                CubeDragController.DraggedCubeDestination.Hole,
                _cubeDescription,
                ped);
        }

        public void OnCubeDragged(PointerEventData ped)
        {
            _lazyGameController.instance.drag.OnCubeDragged(ped);
        }

        public void OnCubeDragEnded(PointerEventData ped)
        {
            dragFinished.OnNext(Unit.Default);
            
            _lazyGameController.instance.drag.OnCubeDragEnded(_cubeDescription, ped);
        }
    }
}