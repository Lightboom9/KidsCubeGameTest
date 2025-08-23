using KCGT.Presenters.UI;
using UnityEngine;

namespace KCGT.Views.UI
{
    public class MainLevelUIView : BaseView<MainLevelUIPresenter>
    {
        [SerializeField]
        private CubeScrollElementView[] _cubeScrollElementViews;

        protected override void OnAttached()
        {
            base.OnAttached();

            for (var i = 0; i < _cubeScrollElementViews.Length; i++)
            {
                if (i < _presenter.cubePresenters.Length)
                {
                    _cubeScrollElementViews[i].gameObject.SetActive(true);

                    Bind(_cubeScrollElementViews[i], _presenter.cubePresenters[i]);
                }
                else
                {
                    _cubeScrollElementViews[i].gameObject.SetActive(false);
                }
            }
        }
    }
}