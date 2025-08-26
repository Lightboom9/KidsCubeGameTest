using KCGT.Data;
using KCGT.DependencyInjection;
using KCGT.Presenters.UI;
using UniRx;

namespace KCGT.Game
{
    public class HintController
    {
        private readonly Localization _localization = Injector.Inject<Localization>();

        public HintTextPresenter hintTextPresenter { get; } = new();

        public void ShowHintTerm(string term)
        {
            hintTextPresenter.text = _localization.GetTermTranslation(term);
            hintTextPresenter.playAnimation.OnNext(Unit.Default);
        }
    }
}