using KCGT.DependencyInjection;
using KCGT.Game;
using UniRx;
using UnityEngine;

namespace KCGT.Presenters.UI
{
    public class ActionCubesPresenter : BasePresenter
    {
        private readonly GameController _gameController = Injector.Inject<GameController>();

        public Subject<(Sprite, Vector3)> playBuildMissAnimation { get; } = new();
        public Subject<(Sprite, Vector3)> playHoleAnimation { get; } = new();

        public ActionCubesPresenter()
        {
            Bind(_gameController.action.actionCubeAnimationStarted, OnActionCubeAnimationStarted);
        }

        private void OnActionCubeAnimationStarted((
            Sprite sprite,
            Vector3 position,
            ActionCubesController.AnimationType animType) info)
        {
            switch (info.animType)
            {
                case ActionCubesController.AnimationType.BuildMiss:
                    playBuildMissAnimation.OnNext((info.sprite, info.position));
                    break;
                case ActionCubesController.AnimationType.Hole:
                    playHoleAnimation.OnNext((info.sprite, info.position));
                    break;
            }
        }
    }
}