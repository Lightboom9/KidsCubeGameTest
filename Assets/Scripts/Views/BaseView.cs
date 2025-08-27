using System;
using System.Collections.Generic;
using KCGT.Presenters;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace KCGT.Views
{
    public interface IView
    {
        void Detach();
    }

    public abstract class BaseView<T> : MonoBehaviour, IDisposable, IView where T : BasePresenter
    {
        private List<IView> _boundViews = new();
        private List<IDisposable> _boundSubscriptions = new();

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
            if (!isAttached)
            {
                return;
            }

            _presenter.DetachView();

            OnDetached();

            _presenter = null;
        }

        protected void Bind<TPresenter>(BaseView<TPresenter> view, TPresenter presenter) where TPresenter : BasePresenter
        {
            view.Attach(presenter);

            _boundViews.Add(view);
        }

        protected void Bind<TBind>(IObservable<TBind> observable, Action<TBind> action)
        {
            _boundSubscriptions.Add(observable.Subscribe(action));
        }

        protected void Bind(Button button, Action action)
        {
            Bind(button.OnClickAsObservable(), _ => action());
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