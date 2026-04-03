# LazyPan 架构指南

> 本文档介绍 LazyPan 框架的核心概念、组件与设计约定。

---

## 1. 架构概述

LazyPan 是一个基于 **数据驱动** 的游戏框架，采用 **实体-组件-系统**（ECS-like）的设计思想，但做了大量简化和 Unity 原生化适配。

### 1.1 核心理念

- **数据与逻辑分离**：游戏数据存储在 Entity 的 Data 容器中，逻辑写在 Behaviour 中
- **标签化组件访问**：通过字符串标签（LabelStr）而非类型来获取组件
- **消息驱动通信**：系统间通过 MessageRegister 进行松耦合通信
- **行为模块化**：每个功能封装为一个 Behaviour 类

### 1.2 核心类型

| 类型 | 职责 |
|------|------|
| `Entity` | 游戏对象的运行时容器，持有关联的数据和配置 |
| `Behaviour` | 游戏逻辑脚本，附着在 Entity 上运行 |
| `Comp` | Unity 组件的容器，通过标签访问 |
| `Data` | 数据容器，封装基础类型（IntData、FloatData 等） |
| `Loader` | 资源加载器，统一管理 Prefab、Asset 的加载 |
| `MessageRegister` | 消息分发器，处理系统间通信 |
| `Flow` | 场景流程控制器，管理场景初始化和切换 |

---

## 2. Entity 系统

### 2.1 什么是 Entity

Entity 是 LazyPan 中的"游戏对象"抽象，比 Unity 的 GameObject 多了一层数据封装。

```csharp
public class Entity {
    public int ID;              // 全局唯一标识符
    public string Sign;         // 实体类型标识（如 "Obj_武器_霰弹枪"）
    public string Type;         // 实体分类（如 "Player"、"Robot"）
    public GameObject Prefab;  // 关联的 Prefab 实例
    public ObjConfig ObjConfig;// Prefab 上的数据配置
    public Data Data;          // 运行时数据容器
}
```

### 2.2 Entity 的生命周期

```
创建 → 配置 → 运行 → 销毁
  │       │       │
  ▼       ▼       ▼
LoadEntity()  SetBegin...  UnLoadEntity()
```

**创建阶段**：
```csharp
// 通过 Obj 单例加载实体
Entity robot = Obj.Instance.LoadEntity("Obj_机器人_小三角");
```

**配置阶段**：
```csharp
// 设置出生位置
robot.SetBeginLocationInfo(new LocationInformationData() {
    Position = spawnPoint,
    Rotation = Quaternion.identity
});
```

**销毁阶段**：
```csharp
// 卸载实体
Obj.Instance.UnLoadEntity(robot);
```

### 2.3 EntityRegister

EntityRegister 维护全局 Entity 查找表：

```csharp
// 通过 Prefab 实例ID 查找 Entity
EntityRegister.TryGetEntityByBodyPrefabID(instanceID, out Entity entity);

// 通过类型查找
EntityRegister.TryGetEntitiesByType("Robot", out List<Entity> robots);

// 随机获取
EntityRegister.TryGetRandEntityByType("Tower", out Entity tower);

// 范围内查找
EntityRegister.TryGetEntitiesWithinDistance("Robot", position, range, out List<Entity> hits);
```

---

## 3. Behaviour 系统

### 3.1 四种行为模式

LazyPan 定义了四种 Behaviour 模式，分别对应不同的触发时机：

| 模式 | 前缀 | 触发方式 | 典型用途 |
|------|------|----------|----------|
| 自动行为 | `Behaviour_Auto_` | 每帧 Update/LateUpdate | 持续性逻辑（武器射击、敌人AI） |
| 事件行为 | `Behaviour_Event_` | 消息触发 | 一次性事件（升级、结算、创建对象） |
| 触发行为 | `Behaviour_Trigger_` | Unity 碰撞器 | 碰撞检测（拾取物、区域触发） |
| 输入行为 | `Behaviour_Input_` | 玩家输入 | 响应输入（移动、攻击） |

### 3.2 Behaviour 基类结构

```csharp
public class Behaviour {
    protected Entity entity;           // 绑定的实体
    protected string behaviourSign;    // 行为标识

    // 构造函数 - 在实体创建时调用
    public Behaviour(Entity entity, string behaviourSign) {
        this.entity = entity;
        this.behaviourSign = behaviourSign;
        // 1. 获取所需组件
        // 2. 注册 Update 监听
        // 3. 注册消息监听
        // 4. 注册触发器监听
    }

    // 延迟执行 - 注册完成后调用
    public virtual void DelayedExecute() { }

    // 清理 - 实体销毁前调用
    public virtual void Clear() {
        // 注销所有监听
        Game.instance.OnUpdateEvent.RemoveListener(OnUpdate);
        MessageRegister.Instance.UnReg(...);
    }

    // 设置自定义数据
    public void SetBehaviourData(Data data) { }
}
```

### 3.3 自动行为示例

```csharp
public class Behaviour_Auto_RobotHealth : Behaviour {
    private FloatData healthData;
    private FloatData maxHealthData;
    private Slider healthSlider;
    private Image burnImage;

    public Behaviour_Auto_RobotHealth(Entity entity, string sign) : base(entity, sign) {
        // 获取组件
        healthData = Cond.Instance.GetData<FloatData>(entity, LabelStr.HEALTH);
        maxHealthData = Cond.Instance.GetData<FloatData>(entity, LabelStr.ASSEMBLE(LabelStr.MAX, LabelStr.HEALTH));
        healthSlider = Cond.Instance.Get<Slider>(entity, LabelStr.HEALTH);
        burnImage = Cond.Instance.Get<Image>(entity, LabelStr.BURN);

        // 注册更新
        Game.instance.OnUpdateEvent.AddListener(OnUpdate);

        // 注册消息
        MessageRegister.Instance.Reg<int, float, DamageType>(
            MessageCode.MsgDamageRobot, MsgBeDamaged);
    }

    public override void Clear() {
        base.Clear();
        Game.instance.OnUpdateEvent.RemoveListener(OnUpdate);
        MessageRegister.Instance.UnReg<int, float, DamageType>(
            MessageCode.MsgDamageRobot, MsgBeDamaged);
    }
}
```

### 3.4 事件行为示例

```csharp
public class Behaviour_Event_PlayerThreeChooseOne : Behaviour {
    private Comp ui;

    public Behaviour_Event_PlayerThreeChooseOne(Entity entity, string sign) : base(entity, sign) {
        ui = Cond.Instance.Get<Comp>(entity, LabelStr.BODY);
        MessageRegister.Instance.Reg(MessageCode.MsgPlayerLevelUp, OnLevelUp);
    }

    private void OnLevelUp() {
        // 显示升级选择UI
        OpenUI();
        Time.timeScale = 0;
    }
}
```

### 3.5 触发行为示例

```csharp
public class Behaviour_Trigger_PickUpExperiencePoint : Behaviour {
    public Behaviour_Trigger_PickUpExperiencePoint(Entity entity, string sign) : base(entity, sign) {
        Comp trigger = Cond.Instance.Get<Comp>(entity, Label.TRIGGER);
        trigger.OnTriggerEnterEvent.AddListener(OnTriggerEnter);
    }

    private void OnTriggerEnter(Collider other) {
        if (EntityRegister.TryGetEntityByBodyPrefabID(other.gameObject.GetInstanceID(), out Entity entity)) {
            if (entity.Type == "Player") {
                // 拾取逻辑
                PickUp(entity);
            }
        }
    }
}
```

### 3.6 输入行为示例

```csharp
public class Behaviour_Input_PlayerMovement : Behaviour {
    public Behaviour_Input_PlayerMovement(Entity entity, string sign) : base(entity, sign) {
        // 注册输入
        InputRegister.Instance.Load(InputRegister.Motion, OnInput);
    }

    private void OnInput(InputAction.CallbackContext ctx) {
        Vector2 input = ctx.ReadValue<Vector2>();
        // 处理移动
    }
}
```

---

## 4. Comp 与 Cond 系统

### 4.1 Comp 组件容器

Comp 是 Prefab 上的 MonoBehaviour，负责持有一组相关的 Unity 组件和数据：

- Prefab 上的每个子节点挂载一个 Comp
- 每个 Comp 有一个 `label` 字段标识其用途
- Comp 可以持有任意数量的 Unity 组件引用（通过 Inspector 赋值）

### 4.2 Cond 组件访问器

```csharp
// 获取 Transform 组件
Transform body = Cond.Instance.Get<Transform>(entity, LabelStr.BODY);

// 获取 UI 组件
Image healthImg = Cond.Instance.Get<Image>(entity, LabelStr.HEALTH);

// 获取 NavMeshAgent
NavMeshAgent agent = Cond.Instance.Get<NavMeshAgent>(entity, LabelStr.NAVMESHAGENT);

// 获取另一个 Behaviour
Behaviour_Auto_RobotHealth health =
    Cond.Instance.Get<Behaviour_Auto_RobotHealth>(entity, LabelStr.HEALTH);

// 获取触发器
Comp trigger = Cond.Instance.Get<Comp>(entity, Label.TRIGGER);
trigger.OnTriggerEnterEvent.AddListener(callback);
```

### 4.3 数据访问

```csharp
// 获取浮点数数据
Cond.Instance.GetData(entity, LabelStr.HEALTH, out FloatData healthData);
healthData.Float = 100f;

// 获取组合标签的数据
Cond.Instance.GetData(entity, LabelStr.ASSEMBLE(LabelStr.MAX, LabelStr.HEALTH), out FloatData maxHealth);

// 获取自定义数据
Cond.Instance.GetData<SelectPathData, PathData>(entity, LabelStr.WAVE, out waveData);
```

---

## 5. Data 数据类型

### 5.1 基础数据类型

```csharp
public class IntData {
    public int Int;
}

public class FloatData {
    public float Float;
}

public class BoolData {
    public bool Bool;
}

public class StringData {
    public string String;
}

public class Vector3Data {
    public Vector3 Vector3;
}
```

### 5.2 自定义数据类

```csharp
public class SelectPathData : Data {
    public List<PathData> Paths = new List<PathData>();
}

[Serializable]
public class PathData {
    public string Sign;
    public string BehaviourName;      // 升级关联的 Behaviour 名称
    public string Description;        // 显示描述
    public string NextSign;           // 下一个路径
    public int UpgradeLevel;          // 升级等级
}
```

---

## 6. MessageRegister 消息系统

### 6.1 消息注册

```csharp
// 注册无参数消息
MessageRegister.Instance.Reg(MessageCode.MsgPlayerLevelUp, OnLevelUp);

// 注册带参数消息
MessageRegister.Instance.Reg<int, float, DamageType>(
    MessageCode.MsgDamageRobot, OnDamage);

// 取消注册
MessageRegister.Instance.UnReg(MessageCode.MsgPlayerLevelUp, OnLevelUp);
```

### 6.2 消息发送

```csharp
// 无参数消息
MessageRegister.Instance.Dis(MessageCode.MsgPlayerLevelUp);

// 带参数消息
MessageRegister.Instance.Dis(MessageCode.MsgDamageRobot, entityID, damageValue, damageType);
```

### 6.3 消息处理

```csharp
private void OnLevelUp() {
    // 处理升级
}

private void OnDamage(int entityId, float damage, DamageType type) {
    // 处理受伤
}
```

---

## 7. Loader 资源加载

### 7.1 基础加载

```csharp
// 加载 Prefab 并实例化
GameObject go = Loader.LoadGo("名字", "路径", parent, active);

// 加载 Prefab 资源
GameObject prefab = Loader.LoadAsset<GameObject>(AssetType.PREFAB, "Obj/Common/FloatText");

// 加载精灵
Sprite sprite = Loader.LoadAsset<Sprite>(AssetType.SPRITE, "spriteName");

// 加载字体
TMP_FontAsset font = Loader.LoadAsset<TMP_FontAsset>(AssetType.ASSET, "Font/fusion-pixel SDF");

// 加载配置
LocationInformationSetting setting = Loader.LoadLocationInfSetting(sign);
```

### 7.2 Addressables 直接加载

```csharp
// 用于需要异步控制的情况
Texture2D cursor = Addressables.LoadAssetAsync<Texture2D>("Assets/LazyPan/Bundles/Images/鼠标.png")
    .WaitForCompletion();
```

---

## 8. Flow 场景流程

### 8.1 Flow 基类

```csharp
public class Flow {
    public string CurFlowSign;  // 当前流程标识

    public virtual void Init(Flow baseFlow);  // 初始化
    public Comp GetUI();       // 获取关联UI
    public void Next(string targetSign);       // 切换到下一流程
}
```

### 8.2 场景流程实现

```csharp
public class Flow_SceneB : Flow {
    public override void Init(Flow baseFlow) {
        // 加载场景实体
        Entity player = Obj.Instance.LoadEntity("Obj_玩家_玩家");
        Entity tower = Obj.Instance.LoadEntity("Obj_塔_塔");

        // 初始化游戏系统...
    }

    public void Settlement() {
        // 结算并显示结算UI
        Obj.Instance.LoadEntity("Obj_UI_结算");
    }
}
```

---

## 9. Game 全局管理器

```csharp
// Update/LateUpdate 事件（用于 Behaviour 的更新注册）
Game.instance.OnUpdateEvent.AddListener(OnUpdate);
Game.instance.OnLateUpdateEvent.AddListener(OnLateUpdate);

// 场景管理
Game.instance.LoadScene("SceneName");
```

---

## 10. 工具类

### 10.1 ClockUtil 定时器

```csharp
// 延迟执行
ClockUtil.Instance.AlarmAfter(3f, () => {
    MessageRegister.Instance.Dis(MessageCode.MsgRobotDead, entity.ID);
});

// 停止定时器
ClockUtil.Instance.Stop(clock);
```

### 10.2 Sound 音频

```csharp
Sound.Instance.BgmPlay("Sound/xxx");
Sound.Instance.SfxPlay("Sound/xxx");
```

### 10.3 MyMathUtil 数学

```csharp
// 轨迹预测（二次方程求解）
MyMathUtil.ComputeRoot(a, b, c, out float t1, out float t2);

// 圆环可视化
MyMathUtil.CircleLineRenderer(lineRenderer, radius, segments);
MyMathUtil.UpdateCircleRange(lineRenderer, radius);
```

---

## 11. 开发约定

### 11.1 命名约定

| 类型 | 规则 | 示例 |
|------|------|------|
| Entity Sign | `Obj_类型_名称` | `Obj_武器_霰弹枪` |
| Behaviour 类 | `Behaviour_模式_功能名` | `Behaviour_Auto_Shotgun` |
| Comp Label | 小写下划线或驼峰 | `body`, `health`, `trigger` |
| 数据标签 | `ASSEMBLE(A, B)` | `ASSEMBLE(MAX, HEALTH)` |

### 11.2 Prefab 结构约定

```
Prefab Root (Comp: root)
├── Body (Transform: body)
├── Foot (Transform: foot) - 用于地面位置
├── Trigger (Comp: trigger) - 碰撞器
├── HealthBar (Comp: healthBar)
└── ... 其他功能节点
```

### 11.3 Behaviour 编写检查清单

- [ ] 在构造函数中获取所需组件
- [ ] 注册需要的 Update/LateUpdate
- [ ] 注册消息监听
- [ ] 实现 `Clear()` 方法注销所有监听
- [ ] 调用 `base.Clear()`
- [ ] 使用 `ClockUtil` 代替 `Invoke`
- [ ] 处理空引用情况

---

## 12. 相关文档

- [实体与生命周期](./02-实体与生命周期.md)
- [Behaviour 编写规范](../开发规范/03-Behaviour编写规范.md)
- [组件标签约定](../开发规范/04-组件标签约定.md)
