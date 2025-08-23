using System.Collections.Generic;
using KCGT.Presenters;
using UnityEngine;

namespace KCGT.Views
{
    public interface IView
    {
        void Detach();
    }

    public abstract class BaseView<T> : MonoBehaviour, IView where T : BasePresenter
    {
        private List<IView> _boundViews;

        protected T _presenter;

        protected virtual void OnAttached() {
        }

        protected virtual void OnDetached() {
            foreach (var boundView in _boundViews)
            {
                boundView.Detach();
            }

            _boundViews.Clear();
        }

        public void Attach(T presenter)
        {
            _presenter = presenter;
            _presenter.AttachView();

            OnAttached();
        }

        public void Detach()
        {
            OnDetached();

            _presenter.DetachView();
            _presenter = null;
        }

        protected void Bind<TPresenter>(BaseView<TPresenter> view, TPresenter presenter) where TPresenter : BasePresenter
        {
            if (_boundViews == null)
            {
                _boundViews = new();
            }

            view.Attach(presenter);

            _boundViews.Add(view);
        }
    }
}