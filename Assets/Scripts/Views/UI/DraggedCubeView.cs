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
            Bind(_presenter.visibilityChanged, OnVisibilityChanged);
            Bind(_presenter.positionChanged, OnPositionChanged);
        }

        private void OnCubeSpriteChanged(Sprite sprite)
        {
            _cubeImage.sprite = sprite;
        }

        private void OnVisibilityChanged(bool dragged)
        {
            _gameObject.SetActive(dragged);
        }

        private void OnPositionChanged(Vector3 position)
        {
            _transform.position = position;
        }
    }
}