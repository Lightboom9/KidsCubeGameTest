using KCGT.Presenters.UI;
using UnityEngine;
using UnityEngine.UI;

namespace KCGT.Views.UI
{
    public class CubeScrollElementView : BaseView<CubeScrollElementPresenter>
    {
        [SerializeField]
        private Image _cubeImage;

        protected override void OnAttached()
        {
            base.OnAttached();

            _cubeImage.sprite = _presenter.cubeSprite;
        }
    }
}