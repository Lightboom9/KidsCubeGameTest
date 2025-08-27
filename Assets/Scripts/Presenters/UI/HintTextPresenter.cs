using KCGT.DependencyInjection;
using KCGT.Game;
using UniRx;

namespace KCGT.Presenters.UI
{
    public class HintTextPresenter : BasePresenter
    {
        private readonly GameController _gameController = Injector.Inject<GameController>();

        public string text { get; private set; }

        public Subject<Unit> playAnimation { get; } = new();

        public HintTextPresenter()
        {
            Bind(_gameController.hints.showHint, ShowHint);
        }

        public void ShowHint(string hint)
        {
            text = hint;
            playAnimation.OnNext(Unit.Default);
        }
    }
}