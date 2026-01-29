# Best Practices: Hệ Thống Data Management cho Game

## Tổng Quan Kiến Trúc

Hệ thống data được xây dựng trên 2 module chính:
- **AccountData**: Quản lý account, authentication, và đồng bộ dữ liệu với server
- **GameData**: Quản lý resources (vàng, năng lượng, vật phẩm, v.v.)

## Nguyên Tắc Thiết Kế

### 1. Phân Tầng Dữ Liệu (Data Layering)

```
┌─────────────────────────────────────┐
│      UI Layer (Presentation)        │
│  (Chỉ đọc data, không modify)       │
└──────────────┬──────────────────────┘
               │ Events/Subscriptions
┌──────────────▼──────────────────────┐
│   Business Logic Layer              │
│   (Gameplay systems, managers)      │
└──────────────┬──────────────────────┘
               │ Direct Access
┌──────────────▼──────────────────────┐
│      Data Layer (FGameData)          │
│   (Persistence, serialization)      │
└──────────────┬──────────────────────┘
               │ Auto Save/Load
┌──────────────▼──────────────────────┐
│   AccountData Module                │
│   (Server sync, local storage)      │
└─────────────────────────────────────┘
```

### 2. Quy Tắc Phân Loại Dữ Liệu

#### A. Resources (Tài Nguyên)
- **Khi nào dùng**: Dữ liệu có thể tăng/giảm số lượng (vàng, năng lượng, vật phẩm)
- **Cách implement**: Kế thừa từ `AResource`
- **Lưu trữ**: Trong `GameDataCore` hoặc các `FGameData` khác

```csharp
[ResourceInfo("energy")]
public class EnergyResource : AResource
{
    private const int MAX_ENERGY = 100;
    
    public int Quantity { get; private set; }
    
    public override object Get => Quantity;
    
    protected override bool AddInternal(int amount, string data)
    {
        if (amount <= 0) return false;
        
        int newValue = Quantity + amount;
        Quantity = Mathf.Min(newValue, MAX_ENERGY);
        return true;
    }
    
    protected override bool RemoveInternal(int amount, string data)
    {
        if (amount <= 0 || amount > Quantity) return false;
        
        Quantity -= amount;
        return true;
    }
    
    protected override int SetInternal(int value, string data)
    {
        if (value < 0) return 0;
        
        int valueChanged = value - Quantity;
        Quantity = Mathf.Min(value, MAX_ENERGY);
        return valueChanged;
    }
    
    protected override int ResetInternal()
    {
        int before = Quantity;
        Quantity = 0;
        return before;
    }
}
```

#### B. Game State Data (Trạng Thái Game)
- **Khi nào dùng**: Dữ liệu cấu hình, progress, settings
- **Cách implement**: Kế thừa từ `FGameData<T>`
- **Lưu trữ**: Tự động trong `AccountManager.GameDatas`

```csharp
[FGameDataType("player_progress")]
public class PlayerProgressData : FGameData<PlayerProgressData>
{
    public int CurrentLevel { get; set; }
    public int HighestScore { get; set; }
    public List<int> UnlockedLevels { get; set; } = new();
    
    public override void OnUpdateFromServer()
    {
        // Update UI khi data từ server về
        EventBus.Publish(EventNames.PlayerProgressUpdated, this);
    }
    
    public override void PostConstructor()
    {
        if (UnlockedLevels == null)
            UnlockedLevels = new List<int> { 1 };
    }
}
```

#### C. Module-Specific Data (Dữ Liệu Module)
- **Khi nào dùng**: Mỗi module/feature có data riêng
- **Cách implement**: Tạo `FGameData<T>` riêng cho module
- **Ví dụ**: InventoryData, ShopData, AchievementData

```csharp
[FGameDataType("inventory")]
public class InventoryData : FGameData<InventoryData>
{
    public Dictionary<int, int> Items { get; set; } = new();
    
    public void AddItem(int itemId, int quantity)
    {
        if (Items.ContainsKey(itemId))
            Items[itemId] += quantity;
        else
            Items[itemId] = quantity;
            
        Save();
    }
}
```

## Best Practices Chi Tiết

### 1. Resource Management

#### ✅ DO: Sử dụng ResourceCollector cho Resources
```csharp
// Thêm resource
ResourceCollector.Instance.ResourceAdd(ResourceName.Gold, 100, "quest_reward", "quest_system");

// Lắng nghe thay đổi
ResourceCollector.Instance.AddResourceChangeListener((resourceId, amount, data) =>
{
    if (resourceId == ResourceName.Gold)
    {
        UpdateGoldUI();
    }
});
```

#### ❌ DON'T: Tránh truy cập trực tiếp Resource trong Update()
```csharp
// BAD: Truy cập mỗi frame
void Update()
{
    var gold = ResourceCollector.Instance.GetResourceValueInCollector(ResourceName.Gold);
    goldText.text = gold.ToString();
}

// GOOD: Subscribe event và update khi có thay đổi
void Start()
{
    ResourceCollector.Instance.AddResourceChangeListener(OnResourceChanged);
}

void OnResourceChanged(string resourceId, int amount, string data)
{
    if (resourceId == ResourceName.Gold)
        UpdateGoldUI();
}
```

### 2. Data Persistence

#### ✅ DO: Save sau khi modify data
```csharp
public void CompleteLevel(int levelId)
{
    if (!PlayerProgressData.Instance.UnlockedLevels.Contains(levelId + 1))
    {
        PlayerProgressData.Instance.UnlockedLevels.Add(levelId + 1);
    }
    
    PlayerProgressData.Instance.CurrentLevel = levelId + 1;
    PlayerProgressData.Instance.Save(); // Lưu local
}
```

#### ✅ DO: Update server khi cần đồng bộ
```csharp
public void PurchaseItem(int itemId, int cost)
{
    // Modify data
    InventoryData.Instance.AddItem(itemId, 1);
    ResourceCollector.Instance.ResourceRemove(ResourceName.Gold, cost, "shop_purchase", "shop");
    
    // Save và sync server
    InventoryData.Instance.UpdateToServer();
    ResourceCollector.Instance.SaveAndUpdateServerOfResourceData(ResourceName.Gold);
}
```

#### ❌ DON'T: Update server quá thường xuyên
```csharp
// BAD: Update server mỗi frame
void Update()
{
    if (scoreChanged)
        PlayerProgressData.Instance.UpdateToServer();
}

// GOOD: Batch update hoặc update khi có milestone
public void OnLevelComplete()
{
    PlayerProgressData.Instance.UpdateToServer();
}
```

### 3. Event-Driven Communication

#### ✅ DO: Sử dụng Events để decouple modules
```csharp
// Trong PlayerProgressData
public override void OnUpdateFromServer()
{
    EventBus.Publish(EventNames.PlayerProgressUpdated, this);
}

// Trong UI Manager
void Start()
{
    EventBus.Subscribe<PlayerProgressData>(EventNames.PlayerProgressUpdated, OnProgressUpdated);
}

void OnProgressUpdated(PlayerProgressData data)
{
    levelText.text = $"Level: {data.CurrentLevel}";
}
```

#### ❌ DON'T: Direct reference giữa modules
```csharp
// BAD: Direct reference
public class UIManager : MonoBehaviour
{
    void Update()
    {
        var progress = PlayerProgressData.Instance;
        levelText.text = progress.CurrentLevel.ToString();
    }
}

// GOOD: Event-driven
public class UIManager : MonoBehaviour
{
    void Start()
    {
        EventBus.Subscribe<PlayerProgressData>(EventNames.PlayerProgressUpdated, UpdateUI);
    }
    
    void UpdateUI(PlayerProgressData data)
    {
        levelText.text = data.CurrentLevel.ToString();
    }
}
```

### 4. Initialization & Lifecycle

#### ✅ DO: Khởi tạo Resources qua Injector
```csharp
public class CustomResourceInjector : AResourceInject
{
    public override void Inject(Injection injection)
    {
        injection.Invoke(new EnergyResource());
        injection.Invoke(new DiamondResource());
    }
}

public static class GameDataInitializer
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        ResourceInjector.SetInject(new CustomResourceInjector());
    }
}
```

#### ✅ DO: Override PostConstructor cho initialization
```csharp
[FGameDataType("settings")]
public class GameSettingsData : FGameData<GameSettingsData>
{
    public float MusicVolume { get; set; } = 1f;
    public float SfxVolume { get; set; } = 1f;
    public bool IsVibrationEnabled { get; set; } = true;
    
    public override void PostConstructor()
    {
        // Set default values nếu chưa có
        if (MusicVolume == 0 && !HasBeenInitialized())
        {
            MusicVolume = 1f;
            SfxVolume = 1f;
            IsVibrationEnabled = true;
        }
    }
}
```

### 5. Performance Optimization

#### ✅ DO: Cache references trong Awake/Start
```csharp
public class ResourceDisplay : MonoBehaviour
{
    private Text _goldText;
    private Text _energyText;
    
    void Awake()
    {
        _goldText = transform.Find("GoldText").GetComponent<Text>();
        _energyText = transform.Find("EnergyText").GetComponent<Text>();
    }
    
    void Start()
    {
        ResourceCollector.Instance.AddResourceChangeListener(OnResourceChanged);
    }
    
    void OnResourceChanged(string resourceId, int amount, string data)
    {
        if (resourceId == ResourceName.Gold)
            _goldText.text = ResourceCollector.Instance.GetResourceValueInCollector(ResourceName.Gold).ToString();
        else if (resourceId == ResourceName.Energy)
            _energyText.text = ResourceCollector.Instance.GetResourceValueInCollector(ResourceName.Energy).ToString();
    }
}
```

#### ❌ DON'T: GetComponent trong Update
```csharp
// BAD
void Update()
{
    var text = GetComponent<Text>();
    text.text = ResourceCollector.Instance.GetResourceValueInCollector(ResourceName.Gold).ToString();
}
```

### 6. Data Validation & Safety

#### ✅ DO: Validate data trong Resource operations
```csharp
[ResourceInfo("health")]
public class HealthResource : AResource
{
    private const int MAX_HEALTH = 100;
    private const int MIN_HEALTH = 0;
    
    public int Quantity { get; private set; } = MAX_HEALTH;
    
    protected override bool AddInternal(int amount, string data)
    {
        if (amount <= 0) return false;
        
        int newValue = Quantity + amount;
        Quantity = Mathf.Clamp(newValue, MIN_HEALTH, MAX_HEALTH);
        return true;
    }
    
    protected override bool RemoveInternal(int amount, string data)
    {
        if (amount <= 0) return false;
        if (Quantity - amount < MIN_HEALTH) return false;
        
        Quantity -= amount;
        return true;
    }
}
```

#### ✅ DO: Handle null/default values
```csharp
[FGameDataType("achievements")]
public class AchievementData : FGameData<AchievementData>
{
    public Dictionary<int, bool> CompletedAchievements { get; set; }
    
    public override void PostConstructor()
    {
        if (CompletedAchievements == null)
            CompletedAchievements = new Dictionary<int, bool>();
    }
    
    public bool IsCompleted(int achievementId)
    {
        return CompletedAchievements != null && 
               CompletedAchievements.TryGetValue(achievementId, out bool completed) && 
               completed;
    }
}
```

## Cấu Trúc Thư Mục Đề Xuất

```
Assets/
├── 0_Game/
│   ├── Scripts/
│   │   ├── Data/
│   │   │   ├── Resources/
│   │   │   │   ├── GoldResource.cs
│   │   │   │   ├── EnergyResource.cs
│   │   │   │   └── DiamondResource.cs
│   │   │   ├── GameData/
│   │   │   │   ├── PlayerProgressData.cs
│   │   │   │   ├── InventoryData.cs
│   │   │   │   ├── SettingsData.cs
│   │   │   │   └── AchievementData.cs
│   │   │   └── Injectors/
│   │   │       └── GameResourceInjector.cs
│   │   ├── Managers/
│   │   │   ├── DataManager.cs
│   │   │   └── SaveManager.cs
│   │   └── Events/
│   │       └── DataEvents.cs
```

## Checklist Khi Tạo Data Mới

- [ ] Xác định loại data: Resource hay GameState?
- [ ] Nếu là Resource: Kế thừa `AResource`, thêm `[ResourceInfo]`
- [ ] Nếu là GameState: Kế thừa `FGameData<T>`, thêm `[FGameDataType]`
- [ ] Implement validation logic trong Resource operations
- [ ] Override `PostConstructor()` nếu cần init default values
- [ ] Override `OnUpdateFromServer()` nếu cần handle server updates
- [ ] Tạo Injector nếu là Resource mới
- [ ] Subscribe events để update UI khi data thay đổi
- [ ] Đảm bảo gọi `Save()` sau khi modify data
- [ ] Gọi `UpdateToServer()` khi cần sync với server
- [ ] Test save/load và server sync

## Lưu Ý Quan Trọng

1. **Không modify data từ UI layer**: UI chỉ đọc và subscribe events
2. **Batch server updates**: Tránh update server quá thường xuyên
3. **Validate mọi input**: Đảm bảo data luôn trong range hợp lệ
4. **Handle offline mode**: Data vẫn phải save local khi không có internet
5. **Version migration**: Cân nhắc migration strategy khi thay đổi data structure

