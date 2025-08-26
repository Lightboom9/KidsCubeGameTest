using System.Collections.Generic;
using KCGT.Data;
using KCGT.Game;
using UniRx;
using UnityEngine;

namespace KCGT.Core
{
    public class CubeTowerModel : Model
    {
        public class TowerCubeInfo
        {
            public CubeType Cube;
            public float XPercentageOffset;
        }

        private readonly List<TowerCubeInfo> _cubes;
        private readonly SavedPrimitiveType<Vector3> _towerOriginPosition;

        public IReadOnlyList<TowerCubeInfo> currentCubes => _cubes;

        public Subject<(int, TowerCubeInfo)> cubeAdded { get; } = new();
        public Subject<int> cubeRemoved { get; } = new();

        // Не лучшее решение если хочется иметь кросс-сейв между устройствами...
        // Но тут сойдет.
        public Vector3 towerOriginPosition
        {
            get => _towerOriginPosition.value;
            set => _towerOriginPosition.value = value;
        }

        public CubeTowerModel()
        {
            RegisterEntry("cubes", _cubes = new());
            RegisterEntry("origin_positiion", _towerOriginPosition = new());
        }

        public void TryAddCube(CubeType cubeType)
        {
            var xPercentageOffset = 0f;
            if (_cubes.Count > 0)
            {
                var lastOffset = _cubes[^1].XPercentageOffset;
                xPercentageOffset = Random.Range(
                    Mathf.Clamp(lastOffset - 0.5f, -0.5f, 0.5f),
                    Mathf.Clamp(lastOffset + 0.5f, -0.5f, 0.5f));
            }

            var info = new TowerCubeInfo { Cube = cubeType, XPercentageOffset = xPercentageOffset };
            _cubes.Add(info);

            cubeAdded.OnNext((_cubes.Count - 1, info));
        }

        public void RemoveCube(int position)
        {
            if (position >= _cubes.Count || position < 0)
            {
                return;
            }

            cubeRemoved.OnNext(position);

            _cubes.RemoveAt(position);
        }
    }
}