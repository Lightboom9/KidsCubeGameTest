using System;
using System.Collections.Generic;
using UniRx;

namespace KCGT.Presenters
{
    public abstract class BasePresenter : IDisposable
    {
        private int _attachedViewsCount;

        private List<IDisposable> _boundSubscriptions;

        public bool isAttached => _attachedViewsCount > 0;

        protected virtual void OnAttached() {
        }

        protected virtual void OnDetached() {
        }

        protected void Bind<TBind>(IObservable<TBind> observable, Action<TBind> action)
        {
            _boundSubscriptions ??= new();

            _boundSubscriptions.Add(observable.Subscribe(action));
        }

        protected void Bind<TBind>(IObservable<TBind> observable, Subject<TBind> subject)
        {
            Bind(observable, subject.OnNext);
        }

        public void AttachView()
        {
            _attachedViewsCount++;

            OnAttached();
        }

        public void DetachView()
        {
            _attachedViewsCount--;

            OnDetached();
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