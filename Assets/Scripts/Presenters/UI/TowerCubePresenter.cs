using UniRx;
using UnityEngine;

namespace KCGT.Presenters.UI
{
    public class TowerCubePresenter : BasePresenter
    {
        public Subject<bool> visibilityChanged { get; } = new();
        public Subject<Sprite> cubeSpriteChanged { get; } = new();
        // Позиция в UI + количество отступов, равных своей длине.
        public Subject<(Vector3, int)> positionChanged { get; } = new();
    }
}