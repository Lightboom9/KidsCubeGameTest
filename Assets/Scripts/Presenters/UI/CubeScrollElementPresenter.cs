using KCGT.Data.Descriptions;
using KCGT.DependencyInjection;
using KCGT.Game;
using UnityEngine;
using UnityEngine.EventSystems;

namespace KCGT.Presenters.UI
{
    public class CubeScrollElementPresenter : BasePresenter
    {
        private readonly Injector.Lazy<GameController> _lazyGameController = new();

        private readonly CubeDescription _cubeDescription;

        public Sprite cubeSprite => _cubeDescription.CubeSprite;

        public CubeScrollElementPresenter(CubeDescription cubeDescription)
        {
            _cubeDescription = cubeDescription;
        }

        public void OnCubeDragStarted(PointerEventData ped)
        {
            _lazyGameController.instance.drag.OnCubeDragStart(
                CubeDragController.DraggedCubeDestination.BuildZone,
                _cubeDescription,
                ped);
        }

        public void OnCubeDragged(PointerEventData ped)
        {
            _lazyGameController.instance.drag.OnCubeDragged(ped);
        }

        public void OnCubeDragEnded(PointerEventData ped)
        {
            _lazyGameController.instance.drag.OnCubeDragEnded(_cubeDescription, ped);
        }
    }
}