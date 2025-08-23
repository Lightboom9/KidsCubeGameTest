using KCGT.Data.Descriptions;
using UnityEngine;

namespace KCGT.Data.ScriptableObjects
{
    [CreateAssetMenu(fileName = "Levels", menuName = "Data/Level Descriptions", order = 1)]
    // ReSharper disable once ClassNeverInstantiated.Global
    public class LevelDescriptionsScriptableObject : ScriptableObject
    {
        public LevelDescription[] LevelDescriptions;
    }
}
