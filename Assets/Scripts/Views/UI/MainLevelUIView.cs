using KCGT.Presenters.UI;
using UnityEngine;

namespace KCGT.Views.UI
{
    public class MainLevelUIView : BaseView<MainLevelUIPresenter>
    {
        [SerializeField]
        private CubeScrollView _cubeScrollView;

        [SerializeField]
        private DraggedCubeView _draggedCubeView;

        [SerializeField]
        private BuildZoneView _buildZoneView;

        [SerializeField]
        private ActionCubesView _actionCubesView;

        [SerializeField]
        private CubeHoleView _cubeHoleView;

        [SerializeField]
        private HintTextView _hintView;

        protected override void OnAttached()
        {
            base.OnAttached();

            Bind(_cubeScrollView, _presenter.cubeScrollPresenter);
            Bind(_draggedCubeView, _presenter.draggedCubePresenter);
            Bind(_buildZoneView, _presenter.buildZonePresenter);
            Bind(_actionCubesView, _presenter.actionCubesPresenter);
            Bind(_cubeHoleView, _presenter.cubeHolePresenter);
            Bind(_hintView, _presenter.hintTextPresenter);
        }
    }
}