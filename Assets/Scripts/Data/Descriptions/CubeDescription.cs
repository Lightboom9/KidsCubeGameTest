using System;
using KCGT.Game;
using UnityEngine;

namespace KCGT.Data.Descriptions
{
    /// <summary>
    /// Настройка параметров кубов. В дальнейшем могло бы быть больше настроек.
    /// </summary>
    [Serializable]
    public class CubeDescription
    {
        public CubeType Cube;
        public Sprite CubeSprite;
    }
}