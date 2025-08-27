using UniRx;
using UnityEngine;

namespace KCGT.Game
{
    public class ActionCubesController
    {
        public enum AnimationType
        {
            BuildMiss, Hole
        }

        public Subject<(Sprite sprite, Vector3 position, AnimationType animType)>
            actionCubeAnimationStarted { get; } = new();

        public void PlayBuildCubeMissAnimation(Sprite cubeSprite, Vector3 position)
        {
            actionCubeAnimationStarted.OnNext((cubeSprite, position, AnimationType.BuildMiss));
        }

        public void PlayCubeHoleAnimation(Sprite cubeSprite, Vector3 position)
        {
            actionCubeAnimationStarted.OnNext((cubeSprite, position, AnimationType.Hole));
        }
    }
}