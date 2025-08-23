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
        /// <summary>
        /// В идеале, подгружать спрайты стоит по другому, например тут указывать id, и
        /// по нему подгружать нужный спрайт из спрайт атласа.. но для простоты пойдет.
        /// </summary>
        public Sprite CubeSprite;
    }
}