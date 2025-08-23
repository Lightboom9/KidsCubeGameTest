using KCGT.Data.Descriptions;
using KCGT.Presenters.UI;
using UnityEngine.EventSystems;

namespace KCGT.Game
{
    /// <summary>
    /// Отвечает за drag & drop кубов, в основном просто передает данные презентеру.
    /// </summary>
    public class CubeDragController
    {
        public DraggedCubePresenter draggedCubePresenter { get; } = new();

        public void OnCubeDragStart(CubeDescription cubeDescription, PointerEventData ped)
        {
            draggedCubePresenter.cubeSpriteChanged.OnNext(cubeDescription.CubeSprite);
            draggedCubePresenter.draggedStateChanged.OnNext(true);
            draggedCubePresenter.dragged.OnNext(ped);
        }

        public void OnCubeDragged(PointerEventData ped)
        {
            draggedCubePresenter.dragged.OnNext(ped);
        }

        public void OnCubeDragEnded(PointerEventData ped)
        {
            draggedCubePresenter.draggedStateChanged.OnNext(false);
        }
    }
}