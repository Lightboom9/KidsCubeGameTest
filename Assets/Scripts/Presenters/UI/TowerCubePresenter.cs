using UniRx;
using UnityEngine;

namespace KCGT.Presenters.UI
{
    public class TowerCubePresenter : BasePresenter
    {
        public Subject<bool> visibilityChanged { get; } = new();
        public Subject<Sprite> cubeSpriteChanged { get; } = new();
        // Позиция в UI; отступ по X в процентах от длины грани; количество отступов, равных своей длине.
        public Subject<(Vector3, float, int)> positionChanged { get; } = new();
        // Позиция откуда должна быть анимация
        public Subject<Vector3> playAnimation { get; } = new();
    }
}