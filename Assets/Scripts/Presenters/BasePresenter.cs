namespace KCGT.Presenters
{
    public abstract class BasePresenter
    {
        private int _attachedViewsCount;

        public bool isAttached => _attachedViewsCount > 0;

        protected virtual void OnAttached() {
        }

        protected virtual void OnDetached() {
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
    }
}