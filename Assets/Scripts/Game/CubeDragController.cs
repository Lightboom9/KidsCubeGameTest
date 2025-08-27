using KCGT.Data.Descriptions;
using UniRx;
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

        public Subject<Sprite> draggedCubeSpriteChanged { get; } = new();
        public Subject<bool> draggedCubeVisibilityChanged { get; } = new();
        public Subject<Vector3> draggedCubePositionChanged { get; } = new();

        public Vector2 lastDragEndPosition { get; private set; }

        public CubeDragController(GameController gameController)
        {
            _gameController = gameController;
        }

        public void OnCubeDragStart(DraggedCubeDestination destination, CubeDescription cubeDescription, PointerEventData ped)
        {
            if (_isDragging)
            {
                return;
            }

            _isDragging = true;
            _currentDestination = destination;

            draggedCubeSpriteChanged.OnNext(cubeDescription.CubeSprite);
            draggedCubeVisibilityChanged.OnNext(true);
            draggedCubePositionChanged.OnNext(ped.position);
        }

        public void OnCubeDragged(PointerEventData ped)
        {
            if (!_isDragging)
            {
                return;
            }

            draggedCubePositionChanged.OnNext(ped.position);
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
                            _gameController.action.PlayCubeHoleAnimation(cubeDescription.CubeSprite, ped.position);
                        }
                        else
                        {
                            _gameController.action.PlayBuildCubeMissAnimation(cubeDescription.CubeSprite, ped.position);
                        }

                        _gameController.hints.ShowHintTerm("hint.build_hole_miss.text");
                    }

                    break;
                case DraggedCubeDestination.Hole:
                    if (_isPointerInHoleZone)
                    {
                        _gameController.levels.OnCubeDraggedToHole();

                        _gameController.action.PlayCubeHoleAnimation(cubeDescription.CubeSprite, ped.position);
                    }
                    else
                    {
                        _gameController.hints.ShowHintTerm("hint.hole_miss.text");
                    }

                    break;
            }

            draggedCubeVisibilityChanged.OnNext(false);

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