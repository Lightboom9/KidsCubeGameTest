using KCGT.Data;
using KCGT.DependencyInjection;
using UniRx;

namespace KCGT.Game
{
    public class HintController
    {
        private readonly Localization _localization = Injector.Inject<Localization>();

        public Subject<string> showHint { get; } = new();

        public void ShowHintTerm(string term)
        {
            showHint.OnNext(_localization.GetTermTranslation(term));
        }
    }
}