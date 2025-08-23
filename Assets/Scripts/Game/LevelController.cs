using KCGT.Data;
using KCGT.Data.Descriptions;
using KCGT.DependencyInjection;
using KCGT.Presenters.UI;

namespace KCGT.Game
{
    /// <summary>
    /// Класс контролирует уровни игры, в особенности текущий уровень. Сейчас он заведует UI
    /// уровня и его правилами, в дальнейшем он бы также отвечал за "победу", смену уровней
    /// и прочее связаное с уровнями.
    /// </summary>
    public class LevelController
    {
        private readonly GameData _gameData = Injector.Inject<GameData>();

        private LevelDescription _currentLevelDescription;

        public MainLevelUIPresenter mainLevelUIPresenter { get; private set; }

        public void LoadLevel(string levelName)
        {
            _currentLevelDescription = _gameData.levelDescriptions[levelName];

            mainLevelUIPresenter = new MainLevelUIPresenter(_currentLevelDescription);
        }
    }
}