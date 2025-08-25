using KCGT.Presenters.UI;
using UnityEngine;
using UnityEngine.UI;

namespace KCGT.Views.UI
{
    public class TowerCubeView : BaseView<TowerCubePresenter>
    {
        [SerializeField]
        private GameObject _gameObject;

        [SerializeField]
        private RectTransform _rectTransform;

        [SerializeField]
        private Image _cubeImage;

        protected override void OnAttached()
        {
            base.OnAttached();

            Bind(_presenter.visibilityChanged, OnVisibilityChanged);
            Bind(_presenter.cubeSpriteChanged, OnCubeSpriteChanged);
            Bind(_presenter.positionChanged, OnPositionChanged);
        }

        private void OnVisibilityChanged(bool visibility)
        {
            _gameObject.SetActive(visibility);
        }

        private void OnCubeSpriteChanged(Sprite sprite)
        {
            _cubeImage.sprite = sprite;
        }

        private void OnPositionChanged((Vector3, int) positionInfo)
        {
            _rectTransform.position =
                positionInfo.Item1 + new Vector3(0, _rectTransform.rect.height * positionInfo.Item2, 0);
        }
    }
}