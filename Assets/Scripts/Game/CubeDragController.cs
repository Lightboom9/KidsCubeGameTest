using KCGT.Data.Descriptions;
using KCGT.Presenters.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace KCGT.Game
{
    /// <summary>
    /// Отвечает за drag & drop кубов, в основном просто передает данные презентеру.
    /// </summary>
    public class CubeDragController
    {
        private readonly GameController _gameController;

        private bool _isDragging;

        private bool _isPointerInBuildZone;

        public DraggedCubePresenter draggedCubePresenter { get; } = new();

        public Vector2 lastDragEndPosition { get; private set; }

        public CubeDragController(GameController gameController)
        {
            _gameController = gameController;
        }

        public void OnCubeDragStart(CubeDescription cubeDescription, PointerEventData ped)
        {
            _isDragging = true;

            draggedCubePresenter.cubeSpriteChanged.OnNext(cubeDescription.CubeSprite);
            draggedCubePresenter.visibilityChanged.OnNext(true);
            draggedCubePresenter.dragged.OnNext(ped);
        }

        public void OnCubeDragged(PointerEventData ped)
        {
            if (!_isDragging)
            {
                return;
            }

            draggedCubePresenter.dragged.OnNext(ped);
        }

        public void OnCubeDragEnded(CubeDescription cubeDescription, PointerEventData ped)
        {
            if (!_isDragging)
            {
                return;
            }

            lastDragEndPosition = ped.position;

            if (_isPointerInBuildZone)
            {
                _gameController.levels.OnCubeDraggedToBuildZone(cubeDescription, ped);
            }

            draggedCubePresenter.visibilityChanged.OnNext(false);

            _isDragging = false;
        }

        public void OnBuildZonePointerEnter()
        {
            _isPointerInBuildZone = true;
        }

        public void OnBuildZonePointerExit()
        {
            _isPointerInBuildZone = false;
        }
    }
}