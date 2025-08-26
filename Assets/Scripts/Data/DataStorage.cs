using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using KCGT.Core;
using KCGT.Game;
using UnityEngine;

namespace KCGT.Data
{
    /// <summary>
    /// Отвечает за сохранение данных, и их загрузку с помощью сериализации.
    /// Очень простая реализация, без использования нодов и контейнеров.
    /// Из-за этого всевозможные варианты типов приходится хардкодить.
    /// Не лучшее решение, но не хотелось переусложнять в тестовом - плюс данные простые.
    /// </summary>
    public class DataStorage
    {
        private enum TypeCode
        {
            Null = 0,
            Vector3 = 1,
            List = 2,
            TowerCubeInfo = 3
        }

        private const string FileName = "kcgt.bin";
        private const int Version = 1;

        private readonly string _savePath;
        private readonly string _tmpPath;

        public Dictionary<string, Model> savedModels { get; } = new();

        public DataStorage()
        {
            _savePath = $"{Application.persistentDataPath}/{FileName}";
            _tmpPath = $"{_savePath}.tmp";
        }

        public async void SaveData()
        {
            await Task.Run(SaveDataInternal);

            // На случай ошибок, чтобы не стереть имеющийся сейв.
            if (File.Exists(_savePath))
            {
                File.Delete(_savePath);
            }

            File.Move(_tmpPath, _savePath);

            Debug.Log($"Data saved to {_savePath}.");
        }

        private async Task SaveDataInternal()
        {
            // Вообще в идеале стоит использовать кастомную реализцаию stream'а и writer'а
            // которые пишут в массив байтов, и потом этот массив байтов пишется асинхронно в файл.
            // Ноооо опять таки, не хочу переусложнять. Не то чтобы сложная игра с большим количеством данных.
            await using var fileStream = new FileStream(_tmpPath, FileMode.Create, FileAccess.Write);
            await using var binaryWriter = new BinaryWriter(fileStream);

            binaryWriter.Write(Version);

            binaryWriter.Write(savedModels.Count);
            foreach (var modelEntry in savedModels)
            {
                var entries = savedModels[modelEntry.Key].entries;

                binaryWriter.Write(modelEntry.Key);
                binaryWriter.Write(entries.Count);
                foreach (var entry in entries)
                {
                    binaryWriter.Write(entry.Key);
                    WriteObjectValue(binaryWriter, entry.Value);
                }
            }
        }

        public void LoadData()
        {
            if (!File.Exists(_savePath))
            {
                return;
            }

            using var fileStream = new FileStream(_savePath, FileMode.Open, FileAccess.Read);
            using var binaryReader = new BinaryReader(fileStream);

            binaryReader.ReadInt32(); // Version
            
            var modelsCount = binaryReader.ReadInt32();
            for (var i = 0; i < modelsCount; i++)
            {
                var modelKey = binaryReader.ReadString();
                var modelEntryCount = binaryReader.ReadInt32();
                for (var j = 0; j < modelEntryCount; j++)
                {
                    var entryKey = binaryReader.ReadString();
                    var type = (TypeCode)binaryReader.ReadInt32();
                    if (savedModels.TryGetValue(modelKey, out var model) &&
                        model.entries.TryGetValue(entryKey, out var entry))
                    {
                        ReadObjectValue(binaryReader, entry, type);
                    }
                }
            }
        }

        private void WriteObjectValue(BinaryWriter binaryWriter, object obj)
        {
            switch (obj)
            {
                case SavedPrimitiveType<Vector3> v3:
                    binaryWriter.Write((int)TypeCode.Vector3);
                    binaryWriter.Write(v3.value.x);
                    binaryWriter.Write(v3.value.y);
                    binaryWriter.Write(v3.value.z);

                    return;
                case IList list:
                {
                    binaryWriter.Write((int)TypeCode.List);
                    binaryWriter.Write(list.Count);
                    foreach (var value in list)
                    {
                        WriteObjectValue(binaryWriter, value);
                    }

                    return;
                }
                case CubeTowerModel.TowerCubeInfo info:
                    binaryWriter.Write((int)TypeCode.TowerCubeInfo);
                    binaryWriter.Write((int)info.Cube);
                    binaryWriter.Write(info.XPercentageOffset);

                    return;
                default:
                    Debug.LogError($"Error! Cannot write object of type {obj.GetType()}.");

                    break;
            }
        }

        private void ReadObjectValue(BinaryReader binaryReader, object obj, TypeCode type)
        {
            switch (type)
            {
                case TypeCode.Vector3 when obj is SavedPrimitiveType<Vector3> v3:
                    v3.value = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
                    break;
                case TypeCode.List when obj is IList list:
                {
                    var count = binaryReader.ReadInt32();
                    for (var i = 0; i < count; i++)
                    {
                        var elementType = (TypeCode)binaryReader.ReadInt32();

                        object newObj;
                        switch (elementType)
                        {
                            case TypeCode.TowerCubeInfo:
                                newObj = new CubeTowerModel.TowerCubeInfo();
                                break;
                            default:
                                Debug.LogError($"Error! Cannot create an object of type {elementType}.");
                                return;
                        }

                        list.Add(newObj);
                        ReadObjectValue(binaryReader, newObj, elementType);
                    }

                    break;
                }
                case TypeCode.TowerCubeInfo when obj is CubeTowerModel.TowerCubeInfo info:
                    info.Cube = (CubeType)binaryReader.ReadInt32();
                    info.XPercentageOffset = binaryReader.ReadSingle();
                    break;
                default:
                    Debug.LogError($"Error! Cannot read object of type {type}.");

                    break;
            }
        }
    }
}