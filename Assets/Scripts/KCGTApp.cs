using DG.Tweening;
using KCGT.Core;
using KCGT.Data;
using KCGT.Data.ScriptableObjects;
using KCGT.DependencyInjection;
using KCGT.Game;
using KCGT.Other;
using UnityEngine;

namespace KCGT
{
    public class KCGTApp : MonoBehaviour
    {
        [SerializeField]
        private LevelDescriptionsScriptableObject _levelDescriptions;

        [SerializeField]
        private CubeDescriptionsScriptableObject _cubesSettings;

        [SerializeField]
        private RectTransform _canvasRectTransform;

        private DataStorage _dataStorage;

        private void Awake()
        {
            ScalingUtil.canvasRectTransform = _canvasRectTransform;

            DOTween.Init();

            var gameData = Injector.Bind(new GameData());
            gameData.ReadLevelDescriptionsFromSO(_levelDescriptions);
            gameData.ReadCubeDescriptionsFromSO(_cubesSettings);

            Injector.Bind(new Localization());

            _dataStorage = Injector.Bind(new DataStorage());

            Injector.Bind(new GameCore());

            _dataStorage.LoadData();

            var gameController = Injector.Bind(new GameController());
            // Выбора уровней нет, так что просто хардкодом вызываем наш единственный уровень.
            gameController.levels.LoadLevel("level_1");
        }

        private void OnApplicationQuit()
        {
            _dataStorage.SaveData();
        }
    }
}
