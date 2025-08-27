using System;
using DG.Tweening;
using KCGT.Other;
using KCGT.Presenters.UI;
using UnityEngine;
using UnityEngine.UI;

namespace KCGT.Views.UI
{
    /// <summary>
    /// Отвечает за различные дополнительные анимации кубов, вроде исчезания при промахе по башне,
    /// или выкидывания в дыру. Класс отвечает за несколько кубов, чтобы было возможно несколько
    /// одновременных анимаций.
    /// </summary>
    public class ActionCubesView : BaseView<ActionCubesPresenter>
    {
        [Serializable]
        private class ActionCubeInfo
        {
            public GameObject GameObject;
            public RectTransform Transform;
            public Image Image;
        }

        private readonly Color32 _baseColor = new Color32(255, 255, 255, 255);
        private readonly Color32 _transparentColor = new Color32(255, 255, 255, 0);

        [SerializeField]
        private ActionCubeInfo[] _actionCubeInfos;

        [Space]
        [SerializeField]
        private Transform _buildZoneTransform;

        [SerializeField]
        private Transform _destroyHoleTransform;

        private int _nextActionCubeIndex;

        protected override void OnAttached()
        {
            base.OnAttached();

            Bind(_presenter.playBuildMissAnimation, OnPlayBuildMissAnimation);
            Bind(_presenter.playHoleAnimation, OnPlayHoleAnimation);
        }

        private void OnPlayBuildMissAnimation((Sprite cubeSprite, Vector3 position) tuple)
        {
            var info = GetNextActionCubeInfo(tuple.cubeSprite, tuple.position);

            info.Transform.SetParent(_buildZoneTransform);
            info.Transform.DOScale(Vector3.zero, 0.5f);
            info.Transform.DORotate(new Vector3(0, 0, -180), 0.5f);
            DOTween.To(() => info.Image.color, x => info.Image.color = x, _transparentColor, 0.5f);
        }

        private void OnPlayHoleAnimation((Sprite cubeSprite, Vector3 position) tuple)
        {
            var info = GetNextActionCubeInfo(tuple.cubeSprite, tuple.position);

            info.Transform.SetParent(_destroyHoleTransform);
            info.Transform.DOMove(tuple.position - new Vector3(
                    0,
                    600f * ScalingUtil.yScaling, 0),
                    0.8f);
        }

        private void ResetCube(ActionCubeInfo info, Sprite cubeSprite, Vector3 position)
        {
            info.Transform.DOKill();
            info.Image.DOKill();

            info.Transform.position = position;
            info.Transform.localScale = Vector3.one;
            info.Transform.rotation = Quaternion.identity;
            info.Image.sprite = cubeSprite;
            info.Image.color = _baseColor;
        }

        private ActionCubeInfo GetNextActionCubeInfo(Sprite cubeSprite, Vector3 position)
        {
            var info = _actionCubeInfos[_nextActionCubeIndex];

            _nextActionCubeIndex++;
            if (_nextActionCubeIndex >= _actionCubeInfos.Length)
            {
                _nextActionCubeIndex = 0;
            }

            ResetCube(info, cubeSprite, position);

            return info;
        }
    }
}