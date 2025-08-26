using KCGT.DependencyInjection;
using KCGT.Game;
using KCGT.Views.UI;
using UnityEngine;

namespace KCGT
{
    /// <summary>
    /// Контроллер для уровней, используется по сути только для биндинга.
    /// </summary>
    public class LevelUIController : MonoBehaviour
    {
        private GameController _gameController;

        [SerializeField]
        private MainLevelUIView _mainLevelUIView;

        [SerializeField]
        private BuildZoneView _buildZoneView;
        
        [SerializeField]
        private ActionCubesView _actionCubesView;

        private void Start()
        {
            // В реальной игре можно бы было сделать инжект в конструкторе как обычно, т.к. сцена для уровней
            // подружалась бы 100% после всякого биндинга в KCGTApp. В силу того, что у нас только один уровень...
            // сделано было так. Что поделать.
            _gameController = Injector.Inject<GameController>();

            _mainLevelUIView.Attach(_gameController.levels.mainLevelUIPresenter);
            _buildZoneView.Attach(_gameController.levels.buildZonePresenter);
            _actionCubesView.Attach(_gameController.levels.actionCubesPresenter);
        }
    }
}