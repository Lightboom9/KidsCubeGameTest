using UniRx;
using UnityEngine;

namespace KCGT.Presenters.UI
{
    public class ActionCubesPresenter : BasePresenter
    {
        public Subject<(Sprite, Vector3)> playBuildMissAnimation { get; } = new();
        public Subject<(Sprite, Vector3)> playHoleAnimation { get; } = new();
    }
}