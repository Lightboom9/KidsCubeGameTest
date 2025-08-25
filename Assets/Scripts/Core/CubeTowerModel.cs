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
            public float XOffset;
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

        public bool TryAddCube(CubeType cubeType)
        {
            // TODO check ruleset
            // TODO also return reason for adding/not adding, as there can be several
            // TODO also random offeset

            var info = new TowerCubeInfo { Cube = cubeType, XOffset = 0 };
            _cubes.Add(info);

            cubeAdded.OnNext((_cubes.Count - 1, info));

            return true;
        }

        public bool TryRemoveCube(int position)
        {
            if (position >= _cubes.Count)
            {
                return false;
            }

            cubeRemoved.OnNext(position);

            _cubes.RemoveAt(position);

            return true;
        }
    }
}