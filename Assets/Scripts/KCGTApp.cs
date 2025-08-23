using KCGT.Data;
using KCGT.Data.ScriptableObjects;
using KCGT.Injector;
using UnityEngine;

public class KCGTApp : MonoBehaviour
{
    [SerializeField]
    private LevelDescriptionsScriptableObject _levelDescriptions;

    [SerializeField]
    private CubeDescriptionsScriptableObject _cubesSettings;

    private void Awake()
    {
        var gameData = Injector.Bind(new GameData());
        gameData.ReadLevelDescriptionsFromSO(_levelDescriptions);
        gameData.ReadCubeDescriptionsFromSO(_cubesSettings);
    }
}
