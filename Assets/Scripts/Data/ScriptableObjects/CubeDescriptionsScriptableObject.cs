using KCGT.Data.Descriptions;
using UnityEngine;

namespace KCGT.Data.ScriptableObjects
{
    [CreateAssetMenu(fileName = "Cube Descriptions", menuName = "Data/Cube Descriptions", order = 2)]
    // ReSharper disable once ClassNeverInstantiated.Global
    public class CubeDescriptionsScriptableObject : ScriptableObject
    {
        public CubeDescription[] CubeDescriptions;
    }
}