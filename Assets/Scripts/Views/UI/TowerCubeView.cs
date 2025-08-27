using DG.Tweening;
using KCGT.Other;
using KCGT.Presenters.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KCGT.Views.UI
{
    public class TowerCubeView : BaseView<TowerCubePresenter>, IBeginDragHandler, IDragHandler, IEndDragHandler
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

            Bind(_presenter.changed, _ => OnChanged());
            Bind(_presenter.playCreateAnimation, OnPlayCreateAnimation);
            Bind(_presenter.playSlideDownAnimation, _ => OnPlaySlideDownAnimation());

            OnChanged();
            _cubeImage.color = new(_cubeImage.color.r, _cubeImage.color.g, _cubeImage.color.b, 1f);
        }

        private void OnChanged()
        {
            _gameObject.SetActive(_presenter.isVisible);
            _cubeImage.sprite = _presenter.cubeSprite;
            
            _rectTransform.position = _presenter.basePosition + new Vector3(
                _rectTransform.rect.width * _presenter.xPercentageOffset * ScalingUtil.xScaling,
                _rectTransform.rect.height * _presenter.ySidesOffset * ScalingUtil.yScaling,
                0);
        }

        private void OnPlayCreateAnimation(Vector3 initialPosition)
        {
            var endPosition = _cubeImageTransform.position;
            _cubeImageTransform.position = initialPosition;
            _cubeImageTransform.DOJump(
                endPosition,
                _cubeImageTransform.rect.height * 0.75f * ScalingUtil.yScaling,
                1,
                0.5f);
        }

        private void OnPlaySlideDownAnimation()
        {
            _cubeImageTransform.DOKill(true);

            var endPosition = _cubeImageTransform.position;
            _cubeImageTransform.position = endPosition + new Vector3(
                0,
                _rectTransform.rect.height * ScalingUtil.yScaling,
                0);
            _cubeImageTransform.DOMove(endPosition, 0.5f);
        }

        public void OnBeginDrag(PointerEventData ped)
        {
            _presenter.OnCubeDragStarted(ped);

            _cubeImage.color = new(_cubeImage.color.r, _cubeImage.color.g, _cubeImage.color.b, 0.4f);
        }

        public void OnDrag(PointerEventData ped)
        {
            _presenter.OnCubeDragged(ped);
        }

        public void OnEndDrag(PointerEventData ped)
        {
            _presenter.OnCubeDragEnded(ped);

            _cubeImage.color = new(_cubeImage.color.r, _cubeImage.color.g, _cubeImage.color.b, 1f);
        }
    }
}