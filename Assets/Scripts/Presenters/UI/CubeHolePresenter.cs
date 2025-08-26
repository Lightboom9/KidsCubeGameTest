using KCGT.Game;

namespace KCGT.Presenters.UI
{
    public class CubeHolePresenter : BasePresenter
    {
        private readonly GameController _gameController;

        public CubeHolePresenter(GameController gameController)
        {
            _gameController = gameController;
        }

        public void OnPointerEnter()
        {
            _gameController.drag.OnHoleZonePointerEnter();
        }

        public void OnPointerExit()
        {
            _gameController.drag.OnHoleZonePointerExit();
        }
    }
}