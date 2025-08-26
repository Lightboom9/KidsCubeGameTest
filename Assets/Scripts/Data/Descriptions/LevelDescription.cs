using System;
using KCGT.Game;

namespace KCGT.Data.Descriptions
{
    /// <summary>
    /// Настройка уровней игры. Если в ней в дальнейшем буду уровни.. и/или какие-то более сложные данные.
    /// </summary>
    [Serializable]
    public class LevelDescription
    {
        public string Name;
        public string Ruleset = "free";
        public CubeType[] AvailableCubes;
    }
}