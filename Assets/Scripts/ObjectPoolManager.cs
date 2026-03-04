using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

/// <summary>
/// 对象池管理器，用于管理和复用游戏对象以提高性能
/// </summary>
public class ObjectPoolManager : MonoBehaviour
{
    /// <summary>
    /// 是否将对象池添加到DontDestroyOnLoad中，使其在场景切换时保持存在
    /// </summary>
    [SerializeField] private bool _addToDontDestroyOnLoad = false;

    /// <summary>
    /// 存储所有对象池的根容器
    /// </summary>
    private GameObject _emptyHolder;

    /// <summary>
    /// 静态变量，用于存储不同类型的对象池容器
    /// </summary>
    private static GameObject _particleSystemsEmpty; // 粒子系统对象池容器

    private static GameObject _gameObjectsEmpty; // 游戏对象对象池容器
    private static GameObject _soundFXEmpty; // 音效对象池容器

    /// <summary>
    /// 存储预设与对应对象池的映射关系
    /// </summary>
    private static Dictionary<GameObject, ObjectPool<GameObject>> _objectPools;

    /// <summary>
    /// 存储克隆对象与原始预设的映射关系
    /// </summary>
    private static Dictionary<GameObject, GameObject> _cloneToPrefabMap;

    /// <summary>
    /// 对象池类型枚举
    /// </summary>
    public enum PoolType
    {
        ParticleSystems, // 粒子系统对象池
        GameObjects, // 游戏对象对象池
        SoundFX // 音效对象池
    }

    /// <summary>
    /// 当前使用的对象池类型
    /// </summary>
    public static PoolType PoolingType;

    /// <summary>
    /// 初始化对象池管理器，创建必要的数据结构和空对象容器
    /// </summary>
    private void Awake()
    {
        _objectPools = new Dictionary<GameObject, ObjectPool<GameObject>>();
        _cloneToPrefabMap = new Dictionary<GameObject, GameObject>();

        SetupEmpties();
    }

    /// <summary>
    /// 设置对象池的层级结构，创建用于组织不同对象池类型的空游戏对象
    /// </summary>
    private void SetupEmpties()
    {
        _emptyHolder = new GameObject("Object Pools");

        _particleSystemsEmpty = new GameObject("Particle Effects");
        _particleSystemsEmpty.transform.SetParent(_emptyHolder.transform);

        _gameObjectsEmpty = new GameObject("GameObjects");
        _gameObjectsEmpty.transform.SetParent(_emptyHolder.transform);

        _soundFXEmpty = new GameObject("Sound FX");
        _soundFXEmpty.transform.SetParent(_emptyHolder.transform);

        if (_addToDontDestroyOnLoad)
            DontDestroyOnLoad(_particleSystemsEmpty.transform.root);
    }

    /// <summary>
    /// 根据预设创建对象池，使用位置和旋转参数
    /// </summary>
    /// <param name="prefab">要创建对象池的预设</param>
    /// <param name="pos">对象实例化时的位置</param>
    /// <param name="rot">对象实例化时的旋转</param>
    /// <param name="poolType">对象池类型，默认为GameObjects</param>
    private static void CreatePool(GameObject prefab, Vector3 pos, Quaternion rot,
        PoolType poolType = PoolType.GameObjects)
    {
        ObjectPool<GameObject> pool = new ObjectPool<GameObject>(
            createFunc: () => CreateObject(prefab, pos, rot, poolType),
            actionOnGet: OnGetObject,
            actionOnRelease: OnReleaseObject,
            actionOnDestroy: OnDestroyObject
        );

        _objectPools.Add(prefab, pool);
    }

    /// <summary>
    /// 根据预设创建对象池，使用父级变换和旋转参数
    /// </summary>
    /// <param name="prefab">要创建对象池的预设</param>
    /// <param name="parent">对象实例化的父级变换</param>
    /// <param name="rot">对象实例化时的旋转</param>
    /// <param name="poolType">对象池类型，默认为GameObjects</param>
    private static void CreatePool(GameObject prefab, Transform parent, Quaternion rot,
        PoolType poolType = PoolType.GameObjects)
    {
        ObjectPool<GameObject> pool = new ObjectPool<GameObject>(
            createFunc: () => CreateObject(prefab, parent, rot, poolType),
            actionOnGet: OnGetObject,
            actionOnRelease: OnReleaseObject,
            actionOnDestroy: OnDestroyObject
        );

        _objectPools.Add(prefab, pool);
    }

    /// <summary>
    /// 创建对象实例，使用位置和旋转参数
    /// </summary>
    /// <param name="prefab">要实例化的预设</param>
    /// <param name="pos">实例化位置</param>
    /// <param name="rot">实例化旋转</param>
    /// <param name="poolType">对象池类型</param>
    /// <returns>创建的游戏对象实例</returns>
    private static GameObject CreateObject(GameObject prefab, Vector3 pos, Quaternion rot,
        PoolType poolType = PoolType.GameObjects)
    {
        prefab.SetActive(false);

        GameObject obj = Instantiate(prefab, pos, rot);

        prefab.SetActive(true);

        GameObject parentObject = SetParentObject(poolType);
        obj.transform.SetParent(parentObject.transform);

        return obj;
    }

    /// <summary>
    /// 创建对象实例，使用父级变换和旋转参数
    /// </summary>
    /// <param name="prefab">要实例化的预设</param>
    /// <param name="parent">父级变换</param>
    /// <param name="rot">实例化旋转</param>
    /// <param name="poolType">对象池类型</param>
    /// <returns>创建的游戏对象实例</returns>
    private static GameObject CreateObject(GameObject prefab, Transform parent, Quaternion rot,
        PoolType poolType = PoolType.GameObjects)
    {
        prefab.SetActive(false);

        GameObject obj = Instantiate(prefab, parent);

        obj.transform.localPosition = Vector3.zero;
        obj.transform.localRotation = rot;
        obj.transform.localScale = Vector3.one;

        prefab.SetActive(true);

        return obj;
    }

    /// <summary>
    /// 从对象池获取对象时执行的操作
    /// </summary>
    /// <param name="obj">获取的对象</param>
    private static void OnGetObject(GameObject obj)
    {
        // optional logic
    }

    /// <summary>
    /// 将对象释放回对象池时执行的操作
    /// </summary>
    /// <param name="obj">释放的对象</param>
    private static void OnReleaseObject(GameObject obj)
    {
        obj.SetActive(false);
    }

    /// <summary>
    /// 销毁对象池中的对象时执行的操作
    /// </summary>
    /// <param name="obj">销毁的对象</param>
    private static void OnDestroyObject(GameObject obj)
    {
        if (_cloneToPrefabMap.ContainsKey(obj))
        {
            _cloneToPrefabMap.Remove(obj);
        }
    }

    /// <summary>
    /// 根据对象池类型设置父级对象
    /// </summary>
    /// <param name="poolType">对象池类型</param>
    /// <returns>对应的父级对象</returns>
    private static GameObject SetParentObject(PoolType poolType)
    {
        switch (poolType)
        {
            case PoolType.ParticleSystems:
                return _particleSystemsEmpty;
            case PoolType.GameObjects:
                return _gameObjectsEmpty;
            case PoolType.SoundFX:
                return _soundFXEmpty;
            default:
                return null;
        }
    }

    /// <summary>
    /// 使用位置和旋转参数生成对象实例
    /// </summary>
    /// <typeparam name="T">返回的对象类型</typeparam>
    /// <param name="objectToSpawn">要生成的预设对象</param>
    /// <param name="spawnPos">生成位置</param>
    /// <param name="spawnRotation">生成旋转</param>
    /// <param name="poolType">对象池类型，默认为GameObjects</param>
    /// <returns>生成的对象实例</returns>
    private static T SpawnObject<T>(GameObject objectToSpawn, Vector3 spawnPos, Quaternion spawnRotation,
        PoolType poolType = PoolType.GameObjects) where T : Object
    {
        if (!_objectPools.ContainsKey(objectToSpawn))
        {
            CreatePool(objectToSpawn, spawnPos, spawnRotation, poolType);
        }

        GameObject obj = _objectPools[objectToSpawn].Get();

        if (obj != null)
        {
            if (!_cloneToPrefabMap.ContainsKey(obj))
            {
                _cloneToPrefabMap.Add(obj, objectToSpawn);
            }

            obj.transform.position = spawnPos;
            obj.transform.rotation = spawnRotation;
            obj.SetActive(true);

            if (typeof(T) == typeof(GameObject))
            {
                return obj as T;
            }

            T component = obj.GetComponent<T>();
            if (component == null)
            {
                Debug.LogError($"Object {objectToSpawn.name} doesn't have component of type {typeof(T)}");
                return null;
            }

            return component;
        }

        return null;
    }

    /// <summary>
    /// 使用组件类型和位置参数生成对象实例
    /// </summary>
    /// <typeparam name="T">组件类型</typeparam>
    /// <param name="typePrefab">预设组件</param>
    /// <param name="spawnPos">生成位置</param>
    /// <param name="spawnRotation">生成旋转</param>
    /// <param name="poolType">对象池类型，默认为GameObjects</param>
    /// <returns>生成的组件实例</returns>
    public static T SpawnObject<T>(T typePrefab, Vector3 spawnPos, Quaternion spawnRotation,
        PoolType poolType = PoolType.GameObjects) where T : Component
    {
        return SpawnObject<T>(typePrefab.gameObject, spawnPos, spawnRotation, poolType);
    }

    /// <summary>
    /// 使用游戏对象和位置参数生成对象实例
    /// </summary>
    /// <param name="objectToSpawn">要生成的预设对象</param>
    /// <param name="spawnPos">生成位置</param>
    /// <param name="spawnRotation">生成旋转</param>
    /// <param name="poolType">对象池类型，默认为GameObjects</param>
    /// <returns>生成的游戏对象实例</returns>
    public static GameObject SpawnObject(GameObject objectToSpawn, Vector3 spawnPos, Quaternion spawnRotation,
        PoolType poolType = PoolType.GameObjects)
    {
        return SpawnObject<GameObject>(objectToSpawn, spawnPos, spawnRotation, poolType);
    }

    /// <summary>
    /// 使用父级变换和旋转参数生成对象实例
    /// </summary>
    /// <typeparam name="T">返回的对象类型</typeparam>
    /// <param name="objectToSpawn">要生成的预设对象</param>
    /// <param name="parent">父级变换</param>
    /// <param name="spawnRotation">生成旋转</param>
    /// <param name="poolType">对象池类型，默认为GameObjects</param>
    /// <returns>生成的对象实例</returns>
    private static T SpawnObject<T>(GameObject objectToSpawn, Transform parent, Quaternion spawnRotation,
        PoolType poolType = PoolType.GameObjects) where T : Object
    {
        if (!_objectPools.ContainsKey(objectToSpawn))
        {
            CreatePool(objectToSpawn, parent, spawnRotation, poolType);
        }

        GameObject obj = _objectPools[objectToSpawn].Get();

        if (obj != null)
        {
            if (!_cloneToPrefabMap.ContainsKey(obj))
            {
                _cloneToPrefabMap.Add(obj, objectToSpawn);
            }

            obj.transform.SetParent(parent);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = spawnRotation;
            obj.SetActive(true);

            if (typeof(T) == typeof(GameObject))
            {
                return obj as T;
            }

            T component = obj.GetComponent<T>();
            if (component == null)
            {
                Debug.LogError($"Object {objectToSpawn.name} doesn't have component of type {typeof(T)}");
                return null;
            }

            return component;
        }

        return null;
    }

    /// <summary>
    /// 使用组件类型和父级变换参数生成对象实例
    /// </summary>
    /// <typeparam name="T">组件类型</typeparam>
    /// <param name="typePrefab">预设组件</param>
    /// <param name="parent">父级变换</param>
    /// <param name="spawnRotation">生成旋转</param>
    /// <param name="poolType">对象池类型，默认为GameObjects</param>
    /// <returns>生成的组件实例</returns>
    public static T SpawnObject<T>(T typePrefab, Transform parent, Quaternion spawnRotation,
        PoolType poolType = PoolType.GameObjects) where T : Component
    {
        return SpawnObject<T>(typePrefab.gameObject, parent, spawnRotation, poolType);
    }

    /// <summary>
    /// 使用游戏对象和父级变换参数生成对象实例
    /// </summary>
    /// <param name="objectToSpawn">要生成的预设对象</param>
    /// <param name="parent">父级变换</param>
    /// <param name="spawnRotation">生成旋转</param>
    /// <param name="poolType">对象池类型，默认为GameObjects</param>
    /// <returns>生成的游戏对象实例</returns>
    public static GameObject SpawnObject(GameObject objectToSpawn, Transform parent, Quaternion spawnRotation,
        PoolType poolType = PoolType.GameObjects)
    {
        return SpawnObject<GameObject>(objectToSpawn, parent, spawnRotation, poolType);
    }

    /// <summary>
    /// 将对象返回到对象池中
    /// </summary>
    /// <param name="obj">要返回的对象</param>
    /// <param name="poolType">对象池类型，默认为GameObjects</param>
    public static void ReturnObjectToPool(GameObject obj, PoolType poolType = PoolType.GameObjects)
    {
        if (_cloneToPrefabMap.TryGetValue(obj, out GameObject prefab))
        {
            GameObject parentObject = SetParentObject(poolType);

            if (obj.transform.parent != parentObject.transform)
            {
                obj.transform.SetParent(parentObject.transform);
            }

            if (_objectPools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
            {
                pool.Release(obj);
            }
        }
        else
        {
            Debug.LogWarning("Trying to return an object that is not pooled: " + obj.name);
        }
    }
}