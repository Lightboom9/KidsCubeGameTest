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
        public enum DraggedCubeDestination
        {
            BuildZone, Hole
        }

        private readonly GameController _gameController;

        private bool _isDragging;
        private DraggedCubeDestination _currentDestination;

        private bool _isPointerInBuildZone;
        private bool _isPointerInHoleZone;

        public DraggedCubePresenter draggedCubePresenter { get; } = new();

        public CubeHolePresenter cubeHolePresenter { get; }

        public Vector2 lastDragEndPosition { get; private set; }

        public CubeDragController(GameController gameController)
        {
            _gameController = gameController;

            cubeHolePresenter = new(_gameController);
        }

        public void OnCubeDragStart(DraggedCubeDestination destination, CubeDescription cubeDescription, PointerEventData ped)
        {
            if (_isDragging)
            {
                return;
            }

            _isDragging = true;
            _currentDestination = destination;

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

            switch (_currentDestination)
            {
                case DraggedCubeDestination.BuildZone:
                    if (_isPointerInBuildZone)
                    {
                        _gameController.levels.OnCubeDraggedToBuildZone(cubeDescription, ped);
                    }
                    else
                    {
                        if (_isPointerInHoleZone)
                        {
                            _gameController.levels.actionCubesPresenter.playHoleAnimation.OnNext((
                                cubeDescription.CubeSprite,
                                ped.position));
                        }
                        else
                        {
                            _gameController.levels.actionCubesPresenter.playBuildMissAnimation.OnNext((
                                cubeDescription.CubeSprite,
                                ped.position));
                        }

                        _gameController.hints.ShowHintTerm("hint.build_hole_miss.text");
                    }

                    break;
                case DraggedCubeDestination.Hole:
                    if (_isPointerInHoleZone)
                    {
                        _gameController.levels.OnCubeDraggedToHole();

                        _gameController.levels.actionCubesPresenter.playHoleAnimation.OnNext((
                            cubeDescription.CubeSprite,
                            ped.position));
                    }
                    else
                    {
                        _gameController.hints.ShowHintTerm("hint.hole_miss.text");
                    }

                    break;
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
        
        public void OnHoleZonePointerEnter()
        {
            _isPointerInHoleZone = true;
        }

        public void OnHoleZonePointerExit()
        {
            _isPointerInHoleZone = false;
        }
    }
}