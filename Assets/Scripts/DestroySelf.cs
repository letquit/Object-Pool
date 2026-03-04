using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// 自动销毁组件，用于在启用后延迟销毁游戏对象
/// </summary>
public class DestroySelf : MonoBehaviour
{
    /// <summary>
    /// 当组件被启用时调用，启动销毁协程
    /// </summary>
    private void OnEnable()
    {
        StartCoroutine(Destroy());
    }

    /// <summary>
    /// 延迟销毁协程，等待2.5秒后将游戏对象返回到对象池
    /// </summary>
    /// <returns>协程迭代器</returns>
    private IEnumerator Destroy()
    {
        yield return new WaitForSeconds(2.5f);
        // Destroy(gameObject);
        ObjectPoolManager.ReturnObjectToPool(gameObject, ObjectPoolManager.PoolType.ParticleSystems);
    }
}