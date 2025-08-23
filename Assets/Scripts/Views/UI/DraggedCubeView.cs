using KCGT.Presenters.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KCGT.Views.UI
{
    public class DraggedCubeView : BaseView<DraggedCubePresenter>
    {
        [SerializeField]
        private GameObject _gameObject;

        [SerializeField]
        private Transform _transform;

        [SerializeField]
        private Image _cubeImage;

        protected override void OnAttached()
        {
            base.OnAttached();

            Bind(_presenter.cubeSpriteChanged, OnCubeSpriteChanged);
            Bind(_presenter.draggedStateChanged, OnCubeDraggedStateChanged);
            Bind(_presenter.dragged, OnCubeDragged);
        }

        private void Awake()
        {
            _gameObject.SetActive(false);
        }

        private void OnCubeSpriteChanged(Sprite sprite)
        {
            _cubeImage.sprite = sprite;
        }

        private void OnCubeDraggedStateChanged(bool dragged)
        {
            _gameObject.SetActive(dragged);
        }

        private void OnCubeDragged(PointerEventData ped)
        {
            _transform.position = ped.pointerCurrentRaycast.worldPosition;
        }
    }
}