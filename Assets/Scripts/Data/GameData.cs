using System.Collections.Generic;
using KCGT.Data.Descriptions;
using KCGT.Data.ScriptableObjects;
using KCGT.Game;

namespace KCGT.Data
{
    /// <summary>
    /// Класс для хранения всевозможных данных которые подругажаются. На данный момент только из
    /// scriptable objects, но в дальнейшем тут могла бы быть подгрузка из JSON, получение с
    /// сервера и прочее.
    /// </summary>
    public class GameData
    {
        public Dictionary<string, LevelDescription> levelDescriptions { get; } = new();
        public Dictionary<CubeType, CubeDescription> cubeDescriptions { get; } = new();

        public void ReadLevelDescriptionsFromSO(LevelDescriptionsScriptableObject levelDescriptionsSO)
        {
            foreach (var levelDescription in levelDescriptionsSO.LevelDescriptions)
            {
                levelDescriptions.Add(levelDescription.Name, levelDescription);
            }
        }

        public void ReadCubeDescriptionsFromSO(CubeDescriptionsScriptableObject cubeDescriptionsSO)
        {
            foreach (var cubeDescription in cubeDescriptionsSO.CubeDescriptions)
            {
                cubeDescriptions.Add(cubeDescription.Cube, cubeDescription);
            }
        }
    }
}