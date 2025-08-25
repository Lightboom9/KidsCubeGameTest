using KCGT.Presenters.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KCGT.Views.UI
{
    public class CubeScrollElementView : BaseView<CubeScrollElementPresenter>, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField]
        private Image _cubeImage;

        protected override void OnAttached()
        {
            base.OnAttached();

            _cubeImage.sprite = _presenter.cubeSprite;
            _cubeImage.color = new Color(_cubeImage.color.r, _cubeImage.color.g, _cubeImage.color.b, 1f);
        }

        public void OnBeginDrag(PointerEventData ped)
        {
            _presenter.OnCubeDragStarted(ped);

            _cubeImage.color = new Color(_cubeImage.color.r, _cubeImage.color.g, _cubeImage.color.b, 0.4f);
        }

        public void OnDrag(PointerEventData ped)
        {
            _presenter.OnCubeDragged(ped);
        }

        public void OnEndDrag(PointerEventData ped)
        {
            _presenter.OnCubeDragEnded(ped);

            _cubeImage.color = new Color(_cubeImage.color.r, _cubeImage.color.g, _cubeImage.color.b, 1f);
        }
    }
}