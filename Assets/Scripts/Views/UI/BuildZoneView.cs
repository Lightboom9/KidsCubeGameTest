using System.Collections.Generic;
using KCGT.Presenters.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace KCGT.Views.UI
{
    public class BuildZoneView : BaseView<BuildZonePresenter>, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField]
        private List<TowerCubeView> _towerCubeViews;

        [SerializeField]
        private GameObject _towerCubePrefab;

        private readonly Dictionary<TowerCubePresenter, TowerCubeView> _towerCubeViewMap = new();

        protected override void OnAttached()
        {
            base.OnAttached();

            Bind(_presenter.cubePresenterAdded, OnCubePresenterAdded);
            Bind(_presenter.cubePresenterRemoved, OnCubePresenterRemoved);

            foreach (var presenter in _presenter.towerCubePresenters)
            {
                OnCubePresenterAdded(presenter);
            }
        }

        private void OnCubePresenterAdded(TowerCubePresenter presenter)
        {
            _towerCubeViewMap.Add(presenter, BindTowerCubeView(presenter));
        }

        private void OnCubePresenterRemoved(TowerCubePresenter presenter)
        {
            _towerCubeViewMap[presenter].Detach();
            _towerCubeViewMap.Remove(presenter);
        }

        private TowerCubeView BindTowerCubeView(TowerCubePresenter presenter)
        {
            foreach (var view in _towerCubeViews)
            {
                if (!view.isAttached)
                {
                    Bind(view, presenter);

                    return view;
                }
            }

            var newView = Instantiate(_towerCubePrefab, transform).GetComponent<TowerCubeView>();
            _towerCubeViews.Add(newView);

            Bind(newView, presenter);

            return newView;
        }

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