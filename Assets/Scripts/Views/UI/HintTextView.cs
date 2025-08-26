using DG.Tweening;
using KCGT.Presenters.UI;
using TMPro;
using UnityEngine;

namespace KCGT.Views.UI
{
    public class HintTextView : BaseView<HintTextPresenter>
    {
        [SerializeField]
        private Transform _transform;

        [SerializeField]
        private TextMeshProUGUI _text;

        private Color _defaultTextColor;
        private Color _transparentTextColor;

        private Sequence _animationSequence;

        private void Awake()
        {
            _defaultTextColor = _text.color;
            _transparentTextColor = new(_defaultTextColor.r, _defaultTextColor.g, _defaultTextColor.b, 0f);
        }

        protected override void OnAttached()
        {
            base.OnAttached();

            Bind(_presenter.playAnimation, _ => OnPlayAnimation());
        }

        private void OnPlayAnimation()
        {
            if (_animationSequence != null && _animationSequence.active)
            {
                _animationSequence.Kill();
            }

            _text.text = _presenter.text;
            _text.color = _defaultTextColor;
            _transform.localScale = Vector3.zero;
            
            _animationSequence = DOTween.Sequence();
            _animationSequence.Append(_transform.DOScale(new Vector3(1.25f, 1.25f, 1.25f), 0.4f));
            _animationSequence.Append(_transform.DOScale(Vector3.one, 0.15f));
            _animationSequence.AppendInterval(2f);
            _animationSequence.Append(DOTween.To(() => _text.color, x => _text.color = x, _transparentTextColor, 2f));
        }
    }
}