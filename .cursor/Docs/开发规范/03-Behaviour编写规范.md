# Behaviour 编写规范

> 本文档详细说明如何编写符合 LazyPan 架构的 Behaviour 类，包括四种模式的编写模板和最佳实践。

---

## 1. Behaviour 基类结构

### 1.1 基类定义

```csharp
public class Behaviour {
    protected Entity entity;           // 绑定的实体
    protected string behaviourSign;    // 行为标识

    // 构造函数 - 在实体创建时调用
    public Behaviour(Entity entity, string behaviourSign) {
        this.entity = entity;
        this.behaviourSign = behaviourSign;
    }

    // 延迟执行 - 注册完成后调用
    public virtual void DelayedExecute() { }

    // 清理 - 实体销毁前调用
    public virtual void Clear() { }

    // 设置自定义数据
    public void SetBehaviourData(Data data) { }
}
```

### 1.2 标准 Behaviour 模板

```csharp
using UnityEngine;

public class Behaviour_模式_功能名 : Behaviour {
    #region 字段
    // 组件引用
    private Transform _body;
    private Comp _trigger;
    private Slider _healthSlider;

    // 数据引用
    private FloatData _healthData;
    private FloatData _maxHealthData;
    #endregion

    #region 构造函数
    public Behaviour_模式_功能名(Entity entity, string behaviourSign)
        : base(entity, behaviourSign) {

        // 1. 获取组件引用
        GetComponents();

        // 2. 获取数据引用
        GetData();

        // 3. 注册 Update 监听
        RegisterUpdate();

        // 4. 注册消息监听
        RegisterMessages();

        // 5. 注册触发器监听
        RegisterTriggers();
    }
    #endregion

    #region 生命周期
    public override void DelayedExecute() {
        // 在所有 Behaviour 构造完成后执行
        // 用于初始化依赖于其他 Behaviour 的逻辑
    }

    public override void Clear() {
        // 1. 注销 Update 监听
        UnregisterUpdate();

        // 2. 注销消息监听
        UnregisterMessages();

        // 3. 注销触发器监听
        UnregisterTriggers();

        // 4. 清理其他资源
        Cleanup();

        // 5. 调用基类清理
        base.Clear();
    }
    #endregion

    #region 私有方法
    private void GetComponents() {
        _body = Cond.Instance.Get<Transform>(entity, LabelStr.BODY);
        _trigger = Cond.Instance.Get<Comp>(entity, Label.TRIGGER);
        _healthSlider = Cond.Instance.Get<Slider>(entity, LabelStr.HEALTH);
    }

    private void GetData() {
        Cond.Instance.GetData(entity, LabelStr.HEALTH, out _healthData);
        Cond.Instance.GetData(entity, LabelStr.ASSEMBLE(LabelStr.MAX, LabelStr.HEALTH), out _maxHealthData);
    }

    private void RegisterUpdate() {
        Game.instance.OnUpdateEvent.AddListener(OnUpdate);
        Game.instance.OnLateUpdateEvent.AddListener(OnLateUpdate);
    }

    private void RegisterMessages() {
        MessageRegister.Instance.Reg(MessageCode.MsgPlayerLevelUp, OnLevelUp);
        MessageRegister.Instance.Reg<int, float, DamageType>(MessageCode.MsgDamageRobot, OnDamage);
    }

    private void RegisterTriggers() {
        if (_trigger != null) {
            _trigger.OnTriggerEnterEvent.AddListener(OnTriggerEnter);
            _trigger.OnTriggerExitEvent.AddListener(OnTriggerExit);
        }
    }
    #endregion

    #region Update 逻辑
    private void OnUpdate() {
        // 每帧执行的逻辑
    }

    private void OnLateUpdate() {
        // LateUpdate 通常用于相机跟随等
    }
    #endregion

    #region 消息处理
    private void OnLevelUp() {
        // 处理升级消息
    }

    private void OnDamage(int entityId, float damage, DamageType type) {
        if (entityId != entity.ID) return;
        // 处理受伤
    }
    #endregion

    #region 触发器处理
    private void OnTriggerEnter(Collider other) {
        // 碰撞进入
    }

    private void OnTriggerExit(Collider other) {
        // 碰撞退出
    }
    #endregion

    #region 私有辅助方法
    private void UpdateHealthUI() {
        if (_healthSlider != null && _maxHealthData != null) {
            _healthSlider.value = _healthData.Float / _maxHealthData.Float;
        }
    }

    private void CreateFloatText(float value) {
        // 创建飘字
    }
    #endregion

    #region 注销方法
    private void UnregisterUpdate() {
        Game.instance.OnUpdateEvent.RemoveListener(OnUpdate);
        Game.instance.OnLateUpdateEvent.RemoveListener(OnLateUpdate);
    }

    private void UnregisterMessages() {
        MessageRegister.Instance.UnReg(MessageCode.MsgPlayerLevelUp, OnLevelUp);
        MessageRegister.Instance.UnReg<int, float, DamageType>(MessageCode.MsgDamageRobot, OnDamage);
    }

    private void UnregisterTriggers() {
        if (_trigger != null) {
            _trigger.OnTriggerEnterEvent.RemoveListener(OnTriggerEnter);
            _trigger.OnTriggerExitEvent.RemoveListener(OnTriggerExit);
        }
    }
    #endregion
}
```

---

## 2. 自动行为 (Behaviour_Auto_)

### 2.1 特点

- 每帧执行，持续运行
- 负责持续性的游戏逻辑
- 通常在 Update 中处理

### 2.2 典型使用场景

- 生命值管理（持续检测死亡）
- 武器射击（持续检测目标并射击）
- 敌人 AI（持续移动和追踪）
- UI 更新（持续同步 UI 显示）

### 2.3 示例：生命值管理

```csharp
public class Behaviour_Auto_RobotHealth : Behaviour {
    private FloatData _healthData;
    private FloatData _maxHealthData;
    private FloatData _burnDamage;
    private bool _isBurning;

    public Behaviour_Auto_RobotHealth(Entity entity, string behaviourSign)
        : base(entity, behaviourSign) {

        // 获取数据
        Cond.Instance.GetData(entity, LabelStr.HEALTH, out _healthData);
        Cond.Instance.GetData(entity, LabelStr.ASSEMBLE(LabelStr.MAX, LabelStr.HEALTH), out _maxHealthData);
        Cond.Instance.GetData(entity, LabelStr.BURN_DAMAGE, out _burnDamage);

        // 注册消息
        MessageRegister.Instance.Reg<int, float, DamageType>(
            MessageCode.MsgDamageRobot, MsgBeDamaged);
        MessageRegister.Instance.Reg<int, float, DamageType>(
            MessageCode.MsgBurnEntity, MsgBurn);

        // 注册更新
        Game.instance.OnUpdateEvent.AddListener(OnUpdate);
    }

    private void OnUpdate() {
        // 灼烧持续伤害
        if (_isBurning && _burnDamage != null) {
            _healthData.Float -= _burnDamage.Float * Time.deltaTime;

            if (_healthData.Float <= 0) {
                OnDead();
            }
        }
    }

    private void MsgBeDamaged(int entityId, float damage, DamageType type) {
        if (entityId != entity.ID) return;

        _healthData.Float -= damage;

        if (_healthData.Float <= 0) {
            OnDead();
        }
    }

    private void MsgBurn(int entityId, float damage, DamageType type) {
        if (entityId != entity.ID) return;
        _isBurning = true;
        _burnDamage.Float = damage;
    }

    private void OnDead() {
        // 发送死亡消息
        MessageRegister.Instance.Dis(MessageCode.MsgRobotDead, entity.ID);

        // 清理
        Clear();
    }

    public override void Clear() {
        base.Clear();
        Game.instance.OnUpdateEvent.RemoveListener(OnUpdate);
        MessageRegister.Instance.UnReg<int, float, DamageType>(
            MessageCode.MsgDamageRobot, MsgBeDamaged);
    }
}
```

---

## 3. 事件行为 (Behaviour_Event_)

### 3.1 特点

- 单次执行或按需执行
- 通常由消息触发
- 不需要在 Update 中持续运行

### 3.2 典型使用场景

- 波次生成（消息触发时生成一波敌人）
- 升级选择（升级时显示 UI）
- 结算（游戏结束时显示结算）
- Buff/Debuff 应用（应用一次性效果）

### 3.3 示例：波次生成

```csharp
public class Behaviour_Event_CreateRandomPositionRobot : Behaviour {
    private RobotWaveData _waveData;
    private Transform _spawnPoints;
    private int _currentWaveIndex;

    public Behaviour_Event_CreateRandomPositionRobot(Entity entity, string behaviourSign)
        : base(entity, behaviourSign) {

        // 获取波次配置
        Cond.Instance.GetData<RobotWaveData, WaveData>(entity, LabelStr.WAVE, out _waveData);

        // 获取全局实体上的出生点
        Entity global = Obj.Instance.Obj_全局_全局;
        _spawnPoints = Cond.Instance.Get<Transform>(global, LabelStr.ROBOT_SPAWN_POINT);

        // 注册消息
        MessageRegister.Instance.Reg(MessageCode.MsgStartLevel, OnStartLevel);
        MessageRegister.Instance.Reg(MessageCode.MsgClearRobotCreator, OnClear);
    }

    private void OnStartLevel() {
        // 开始第一波
        CreateWave(_currentWaveIndex);
        _currentWaveIndex++;
    }

    private void CreateWave(int waveIndex) {
        if (waveIndex >= _waveData.Waves.Count) {
            // 所有波次完成
            return;
        }

        WaveData wave = _waveData.Waves[waveIndex];

        // 获取随机出生点
        Transform spawnPoint = _spawnPoints.GetChild(
            Random.Range(0, _spawnPoints.childCount)
        );

        // 生成敌人
        foreach (var instance in wave.WaveInstanceList) {
            for (int i = 0; i < instance.InstanceNumber; i++) {
                // 延迟生成
                ClockUtil.Instance.AlarmAfter(instance.InstanceDelayTime * i, () => {
                    Entity robot = Obj.Instance.LoadEntity(instance.InstanceRobotSign);
                    robot.SetBeginLocationInfo(new LocationInformationData() {
                        Position = spawnPoint.position + Random.insideUnitSphere * 2,
                        Rotation = Quaternion.identity,
                        Scale = Vector3.one
                    });
                });
            }
        }
    }

    private void OnClear() {
        // 清理所有敌人生成器
        Clear();
    }

    public override void Clear() {
        base.Clear();
        MessageRegister.Instance.UnReg(MessageCode.MsgStartLevel, OnStartLevel);
        MessageRegister.Instance.UnReg(MessageCode.MsgClearRobotCreator, OnClear);
    }
}
```

---

## 4. 触发行为 (Behaviour_Trigger_)

### 4.1 特点

- 响应 Unity 碰撞器事件
- 用于拾取物、区域触发等
- 需要正确设置 Collider 和 Trigger

### 4.2 典型使用场景

- 拾取物（经验球、生命药水）
- 区域触发（进入/离开区域）
- 碰撞伤害（敌人碰撞玩家造成伤害）
- 充能区域（玩家进入塔的范围）

### 4.3 示例：经验拾取

```csharp
public class Behaviour_Trigger_PickUpExperiencePoint : Behaviour {
    private FloatData _experienceValue;
    private FloatData _pickMoveSpeed;
    private bool _isAttracted;
    private Transform _playerTransform;

    public Behaviour_Trigger_PickUpExperiencePoint(Entity entity, string behaviourSign)
        : base(entity, behaviourSign) {

        // 获取配置
        Cond.Instance.GetData(entity, LabelStr.EXPERIENCE, out _experienceValue);
        Cond.Instance.GetData(entity, LabelStr.PICK_MOVE_SPEED, out _pickMoveSpeed);

        // 获取玩家引用
        Entity player = GetPlayerEntity();
        if (player != null) {
            _playerTransform = Cond.Instance.Get<Transform>(player, LabelStr.BODY);
        }

        // 注册触发器
        Comp trigger = Cond.Instance.Get<Comp>(entity, Label.TRIGGER);
        trigger.OnTriggerEnterEvent.AddListener(OnTriggerEnter);
    }

    private void OnTriggerEnter(Collider other) {
        if (EntityRegister.TryGetEntityByBodyPrefabID(
                other.gameObject.GetInstanceID(), out Entity entity)) {

            if (entity.Type == EntityType.PLAYER) {
                // 开始被吸引向玩家
                _isAttracted = true;
                _playerTransform = Cond.Instance.Get<Transform>(entity, LabelStr.BODY);
            }
        }
    }

    private void OnUpdate() {
        if (_isAttracted && _playerTransform != null) {
            // 向玩家移动
            Vector3 direction = (_playerTransform.position -
                               entity.Prefab.transform.position).normalized;
            float speed = _pickMoveSpeed != null ? _pickMoveSpeed.Float : 10f;
            entity.Prefab.transform.position +=
                direction * speed * Time.deltaTime;

            // 检测拾取
            float distance = Vector3.Distance(
                entity.Prefab.transform.position,
                _playerTransform.position
            );

            if (distance < 1f) {
                OnPickUp(entity);
            }
        }
    }

    private void OnPickUp(Entity player) {
        // 发送经验消息
        float exp = _experienceValue != null ? _experienceValue.Float : 10f;
        MessageRegister.Instance.Dis(MessageCode.MsgAddExp, player.ID, exp);

        // 销毁拾取物
        ClockUtil.Instance.AlarmAfter(0.1f, () => {
            Obj.Instance.UnLoadEntity(entity);
        });
    }

    public override void Clear() {
        base.Clear();
        Comp trigger = Cond.Instance.Get<Comp>(entity, Label.TRIGGER);
        if (trigger != null) {
            trigger.OnTriggerEnterEvent.RemoveListener(OnTriggerEnter);
        }
        Game.instance.OnUpdateEvent.RemoveListener(OnUpdate);
    }
}
```

---

## 5. 输入行为 (Behaviour_Input_)

### 5.1 特点

- 响应玩家输入
- 使用 InputRegister 注册
- 处理 WASD、按键、鼠标等输入

### 5.2 示例：玩家移动

```csharp
public class Behaviour_Input_PlayerMovement : Behaviour {
    private CharacterController _characterController;
    private FloatData _movementSpeed;
    private FloatData _currentSpeed;
    private Vector3 _velocity;
    private bool _isMoving;

    public Behaviour_Input_PlayerMovement(Entity entity, string behaviourSign)
        : base(entity, behaviourSign) {

        // 获取组件
        _characterController = Cond.Instance.Get<CharacterController>(entity, LabelStr.BODY);
        Cond.Instance.GetData(entity, LabelStr.MOVE_SPEED, out _movementSpeed);
        Cond.Instance.GetData(entity, LabelStr.CURRENT_SPEED, out _currentSpeed);

        // 注册输入
        InputRegister.Instance.Load(InputRegister.Motion, OnInput);
        InputRegister.Instance.Load(InputRegister.Space, OnSpace);
    }

    private void OnInput(InputAction.CallbackContext ctx) {
        if (ctx.performed) {
            Vector2 input = ctx.ReadValue<Vector2>();
            _velocity = Vector3.forward * input.y + Vector3.right * input.x;
            _isMoving = input.magnitude > 0.1f;
        } else if (ctx.canceled) {
            _velocity = Vector3.zero;
            _isMoving = false;
        }
    }

    private void OnSpace(InputAction.CallbackContext ctx) {
        if (ctx.performed) {
            // 执行冲刺/传送
            PerformDash();
        }
    }

    private void OnUpdate() {
        if (_isMoving && _movementSpeed != null) {
            Vector3 movement = _velocity.normalized *
                              _movementSpeed.Float *
                              Time.deltaTime;
            _characterController.Move(movement);
        }
    }

    private void PerformDash() {
        // 冲刺逻辑
    }

    public override void Clear() {
        base.Clear();
        InputRegister.Instance.UnLoad(InputRegister.Motion, OnInput);
        InputRegister.Instance.UnLoad(InputRegister.Space, OnSpace);
        Game.instance.OnUpdateEvent.RemoveListener(OnUpdate);
    }
}
```

---

## 6. 升级 Behaviour 编写

### 6.1 命名规范

```
Behaviour_Auto_[武器名][升级效果]
Behaviour_Event_[功能名][效果]
```

### 6.2 示例：霰弹枪伤害增加

```csharp
public class Behaviour_Auto_ShotGunIncreaseAttack : Behaviour {
    private FloatData _fireDamage;
    private FloatData _originalDamage;
    private const float DAMAGE_MULTIPLIER = 1.5f;

    public Behaviour_Auto_ShotGunIncreaseAttack(Entity entity, string behaviourSign)
        : base(entity, behaviourSign) {

        // 获取霰弹枪武器数据
        // 假设传入的是塔实体，需要找到对应的武器
        Entity tower = Obj.Instance.Obj_塔_塔;
        Entity weapon = FindWeapon(tower, "霰弹枪");

        if (weapon != null) {
            Cond.Instance.GetData(weapon, LabelStr.FIRE_DAMAGE, out _fireDamage);

            if (_fireDamage != null) {
                // 保存原始值并增加
                _originalDamage = _fireDamage.Float;
                _fireDamage.Float *= DAMAGE_MULTIPLIER;
            }
        }
    }

    private Entity FindWeapon(Entity tower, string weaponType) {
        // 根据实际需求实现查找逻辑
        return null;
    }

    public override void Clear() {
        // 恢复原始值
        if (_fireDamage != null && _originalDamage != null) {
            _fireDamage.Float = _originalDamage;
        }
        base.Clear();
    }
}
```

---

## 7. 最佳实践

### 7.1 空引用检查

```csharp
// ❌ 错误：直接使用可能为 null 的引用
_trigger.OnTriggerEnterEvent.AddListener(OnEnter);

// ✅ 正确：先检查
if (_trigger != null) {
    _trigger.OnTriggerEnterEvent.AddListener(OnEnter);
}
```

### 7.2 使用 entityId 而非实体引用

```csharp
// ❌ 错误：传递实体引用
MessageRegister.Instance.Dis(MessageCode.MsgDamage, targetEntity, damage);

// ✅ 正确：传递 ID
MessageRegister.Instance.Dis(MessageCode.MsgDamage, targetEntity.ID, damage);

// 处理时再查找
private void OnDamage(int entityId, float damage) {
    if (EntityRegister.TryGetEntityByID(entityId, out Entity entity)) {
        // 安全使用
    }
}
```

### 7.3 使用 ClockUtil 代替 Invoke

```csharp
// ❌ 错误：使用 Unity 的 Invoke
Invoke(nameof(DelayedAction), 3f);

// ✅ 正确：使用 ClockUtil
ClockUtil.Instance.AlarmAfter(3f, () => {
    // 延迟执行的逻辑
});
```

### 7.4 及时清理

```csharp
public override void Clear() {
    // 1. 清理顺序很重要
    // 2. 先停止新事件触发
    _isActive = false;

    // 3. 注销监听
    Game.instance.OnUpdateEvent.RemoveListener(OnUpdate);
    MessageRegister.Instance.UnReg(..., ...);

    // 4. 停止定时器
    if (_clock != null) {
        ClockUtil.Instance.Stop(_clock);
    }

    // 5. 清理资源
    if (_particle != null) {
        Object.Destroy(_particle);
    }

    // 6. 最后调用基类
    base.Clear();
}
```

---

## 8. 相关文档

- [LazyPan 架构指南](../架构指南/01-LazyPan架构指南.md)
- [命名规范](./01-命名规范.md)
- [组件标签约定](./04-组件标签约定.md)
