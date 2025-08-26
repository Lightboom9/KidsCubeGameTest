using KCGT.Presenters.UI;
using UnityEngine.EventSystems;

namespace KCGT.Views.UI
{
    public class CubeHoleView : BaseView<CubeHolePresenter>, IPointerEnterHandler, IPointerExitHandler
    {
        public void OnPointerEnter(PointerEventData _)
        {
            _presenter.OnPointerEnter();
        }

        public void OnPointerExit(PointerEventData _)
        {
            _presenter.OnPointerExit();
        }
    }
}