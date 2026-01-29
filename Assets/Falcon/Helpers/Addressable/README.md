# Module `Falcon Addressable Helper`

## Tổng quan
- **Tên:** `Falcon Addressable Helper`

- **Giới thiệu:**  
  Module hỗ trợ preload, load, instantiate, và release asset từ hệ thống Unity Addressables một cách an toàn và dễ sử dụng.  
  Cung cấp cả hàm trên Unity Editor để tự động cấu hình asset vào hệ thống Addressables.

- **Các thành phần chính:**
   - `Preload<T>()`: Tải asset trước mà không instantiate.
   - `Load<T>()`: Tải asset async, có retry nếu lỗi.
   - `LoadPrefab<T>()`: Instantiate prefab dưới dạng `Component`.
   - `LoadScriptableObject<T>()`: Tải SO.
   - `Release()`: Giải phóng asset theo path.
   - `MakeAssetAddressable()`: (Editor) Thêm asset vào Addressables group.
   - `IsInAddressables()`: (Editor) Kiểm tra asset có nằm trong hệ thống addressables.

## Quick Start

### 1. Preload prefab trước khi sử dụng
```csharp
AddressableHelper.PreloadPrefab("Assets/Addressables/MyPrefab.prefab");
```

### 2. Load và instantiate prefab
```csharp
var myComp = await AddressableHelper.LoadPrefab<MyComponent>("Assets/Addressables/MyPrefab.prefab", parentTransform);
```

### 3. Load ScriptableObject
```csharp
var config = await AddressableHelper.LoadScriptableObject<MyConfigSO>("Assets/Addressables/Config.asset");
```

### 4. Release asset khi không dùng nữa
```csharp
AddressableHelper.Release("Assets/Addressables/MyPrefab.prefab");
```

## Danh sách đầy đủ API
#### For Editor:

### `MakeAssetAddressable(Object obj, string groupName, bool simplifyName)`
- Thêm asset vào Addressables.

### `IsInAddressables(Object obj)`
- Kiểm tra asset đã nằm trong hệ thống Addressables chưa.

## Chi tiết

### Cơ chế retry khi load asset
- `Load<T>()` sẽ thử lại tối đa `MAX_RETRY_COUNT = 3` lần nếu handle không valid.
- In ra warning hoặc error khi retry fail.

### Cache nội bộ
- `kOperations`: Cache handle đang được giữ.
- `kGameObjects`: Cache các instance prefab đã instantiate.

### Editor Support
- Tự tạo `AddressableAssetSettings` và `Group` nếu chưa có.
- Tự động gán address và lưu lại.

## Lỗi thường gặp

| Lỗi | Nguyên nhân & Cách xử lý |
|-----|--------------------------|
| `Asset was loaded before but not released` | Đã load prefab nhưng chưa gọi `Release()` |
| Không thấy asset sau khi add | Kiểm tra đã gán address hoặc group đúng chưa |
| Handle is invalid | Có thể asset path sai hoặc đã bị unload |