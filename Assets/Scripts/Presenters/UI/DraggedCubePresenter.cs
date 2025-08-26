using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;

namespace KCGT.Presenters.UI
{
    public class DraggedCubePresenter : BasePresenter
    {
        public Subject<Sprite> cubeSpriteChanged { get; } = new();
        public Subject<bool> visibilityChanged { get; } = new();
        public Subject<PointerEventData> dragged { get; } = new();
    }
}