using System;
using System.Collections.Generic;
using KCGT.Presenters;
using UniRx;
using UnityEngine;

namespace KCGT.Views
{
    public interface IView
    {
        void Detach();
    }

    public abstract class BaseView<T> : MonoBehaviour, IDisposable, IView where T : BasePresenter
    {
        private List<IView> _boundViews;
        private List<IDisposable> _boundSubscriptions;

        protected T _presenter;

        public bool isAttached => _presenter != null;

        protected virtual void OnAttached() {
        }

        protected virtual void OnDetached() {
            foreach (var boundView in _boundViews)
            {
                boundView.Detach();
            }

            _boundViews.Clear();

            foreach (var subscription in _boundSubscriptions)
            {
                subscription.Dispose();
            }

            _boundSubscriptions.Clear();
        }

        public void Attach(T presenter)
        {
            if (isAttached)
            {
                Detach();
            }

            _presenter = presenter;

            OnAttached();

            _presenter.AttachView();
        }

        public void Detach()
        {
            _presenter.DetachView();

            OnDetached();

            _presenter = null;
        }

        protected void Bind<TPresenter>(BaseView<TPresenter> view, TPresenter presenter) where TPresenter : BasePresenter
        {
            _boundViews ??= new();

            view.Attach(presenter);

            _boundViews.Add(view);
        }

        protected void Bind<TBind>(IObservable<TBind> observable, Action<TBind> action)
        {
            _boundSubscriptions ??= new();

            _boundSubscriptions.Add(observable.Subscribe(action));
        }

        public void Dispose()
        {
            foreach (var subscription in _boundSubscriptions)
            {
                subscription.Dispose();
            }
        }
    }
}