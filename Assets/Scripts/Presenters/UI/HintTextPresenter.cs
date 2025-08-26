using UniRx;

namespace KCGT.Presenters.UI
{
    public class HintTextPresenter : BasePresenter
    {
        public string text { get; set; }

        public Subject<Unit> playAnimation { get; } = new();
    }
}