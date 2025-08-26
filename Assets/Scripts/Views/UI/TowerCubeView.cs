using DG.Tweening;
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
        private RectTransform _cubeImageTransform;

        [SerializeField]
        private Image _cubeImage;

        protected override void OnAttached()
        {
            base.OnAttached();

            Bind(_presenter.visibilityChanged, OnVisibilityChanged);
            Bind(_presenter.cubeSpriteChanged, OnCubeSpriteChanged);
            Bind(_presenter.positionChanged, OnPositionChanged);
            Bind(_presenter.playAnimation, OnPlayAnimation);
        }

        private void OnVisibilityChanged(bool visibility)
        {
            _gameObject.SetActive(visibility);
        }

        private void OnCubeSpriteChanged(Sprite sprite)
        {
            _cubeImage.sprite = sprite;
        }

        private void OnPositionChanged((Vector3, float, int) positionInfo)
        {
            _rectTransform.position = positionInfo.Item1 + new Vector3(
                _rectTransform.rect.width * positionInfo.Item2,
                _rectTransform.rect.height * positionInfo.Item3,
                0);
        }

        private void OnPlayAnimation(Vector3 initialPosition)
        {
            var endPosition = _cubeImageTransform.position;
            _cubeImageTransform.position = initialPosition;
            _cubeImageTransform.DOJump(endPosition, _cubeImageTransform.rect.height * 0.75f, 1, 0.5f);
        }
    }
}