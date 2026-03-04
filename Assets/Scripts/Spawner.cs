using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 负责处理对象生成的组件，通过鼠标点击在世界坐标中生成物理对象
/// </summary>
public class Spawner : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _objectToSpawn;
    [SerializeField] private Transform _parent;

    /// <summary>
    /// 每帧更新检测鼠标输入并生成对象
    /// </summary>
    private void Update()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            // 获取鼠标屏幕坐标位置
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            // 将屏幕坐标转换为世界坐标
            Vector2 worldPos =
                Camera.main.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y,
                    Camera.main.nearClipPlane));

            // 使用对象池生成对象并设置重力属性
            Rigidbody2D rb = ObjectPoolManager.SpawnObject(_objectToSpawn, _parent, Quaternion.identity,
                ObjectPoolManager.PoolType.ParticleSystems);
            rb.gravityScale = 1f;
        }
    }
}