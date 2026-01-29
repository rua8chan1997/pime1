# Module Stamina (Lives)

## Tổng quan
- **Tên:** `Module_Stamina`
- **Giới thiệu:**  Là module giúp quản lý nhiều loại stamina (lives, energy, ...).
- **Các thành phần chính:**
    -   `StaminaManager.cs`: Gọi các API qua class này.
    -   Prefab `StaminaBar`: để hiển thị số stamina còn lại, thời gian hồi.
    -   Prefab `RefillPopup`: để refill stamina.

## Quick Start
### 1. Import default, config thông tin cơ bản:
- `Falcon/Modules/Lives/Import Assets` để import folder default (prefab, script và sprite). Mặc định đã tạo sẵn 1 hệ thống với StaminaId là `Lives`.
- `Falcon/Modules/Lives/Config` trỏ đến ScriptableObject config của folder default vừa thêm. Trừ StaminaId ra, sửa config cho phù hợp dự án.

### 2. Bỏ qua phần này nếu bạn sử dụng các Modules SaveLoad, quản lý Resources của Falcon:
- Mở file `CustomStaminaManager_ByUser.cs` ra. Class này implement interface `IStaminaManagerCustom`. Ở đây đang implement sẵn hàm `SaveData()`, `SaveNewConfig()`, `GetDateTimeNow()` theo cách sử dụng các Modules mà Falcon tự viết (`ResourceCollector`, `TimeUtils`, ...). Có thể implement lại cho phù hợp với dự án của bạn.
- File `AutoLoadStaminaConfigAfterStart` mặc định thực hiện Register `CustomStaminaManager_ByUser` trên ngay khi bạn Run game, và Load data 1 loại stamina (staminaId: `Lives`). Nếu bạn muốn đổi thời điểm Load hoặc Load nhiều loại Stamina, vào đó xem và sửa lại cho phù hợp nhé.

### 3. StaminaBar, Refill Popup:
- Có 2 prefab trong địa chỉ Asset/FalconAssets/Modules/Lives/Addressable, là `UILivesCountDown` (quản lý bởi `LivesBar.cs`) và `UIPopupRefillLives` (quản lý bởi `RefillLivesPopup.cs`)
- 2 prefab này có option `includeCache` (mặc định là false). Để true false cho phù hợp hoàn cảnh (Để hiểu cơ chế cache, đọc phần chi tiết).
- Nếu sử dụng Module `CoreUI`, bạn không cần quản lý 2 prefab này, chúng sẽ tự được sinh ra đúng chỗ. Nếu không, hãy tự quản lý theo cách của bạn.
- Trong `LivesBar.cs` bạn cứ custom tùy ý, có hàm `OnCLick()` đang được implement sẵn để mở Refill popup (bằng CoreUI của Falcon). Sửa theo cách quản lý popup của bạn.
- Trong `RefillLivesPopup.cs` cũng có thể custom tùy ý. Quan trọng, cần phải custom các hàm OnClick button.

### 4. Các hàm cần gọi đúng lúc đúng chỗ:
Tất cả các hàm bạn cần đều có ở `StaminaManager.cs`, trong region `For User`. Tuy nhiên, cơ bản thì bạn chỉ cần các ví dụ sau:
- VD1: Kiểm tra có thể chơi hay không
```csharp
if (StaminaManager.CanUseStamina())
```
- VD2: Chơi (Bấm play). Tại đây hệ thống sẽ tạm giữ lại stamina mà bạn cần trả.
```csharp
if (StaminaManager.CanUseStamina())
    StaminaManager.UseStamina();
```
- VD3: Khi thắng, và bạn muốn trả lại số stamina đang tạm giữ của User:
```csharp
StaminaManager.ReleaseCacheStamina();
```
- VD4: Khi thua hoặc thoát màn chơi, và bạn muốn xóa bỏ stamina đang tạm giữ của User:
```csharp
StaminaManager.ClearCacheStamina();
```
- VD5: Cộng stamina (khi mua trong shop, được tặng, ...)
```csharp
StaminaManager.IncreaseStamina(quantity);
```
- VD6: Cộng unlimited stamina (khi mua trong shop, được tặng, ...)
```csharp
StaminaManager.AddUnlimitedStaminaTime(minutes * 60);
```
- VD7: Lấy số lượng stamina đang được cache lại (thường dùng để cảnh báo nếu thoát level sẽ mất stamina)
```csharp
Debug.Log(StaminaManager.GetStaminaCacheCount());
```
- VD8: Thay đổi config của user trong runtime (VD như mua gói để tăng giới hạn max, giảm thời gian hồi, ...)
```csharp
SetNewConfig_MaxStamina(newValue);
SetNewConfig_RegentAmount(newValue);
SetNewConfig_RegenIntervalSeconds(newValue);
SetNewConfig_StaminaPerUse(newValue);

ResetConfig_MaxStamina();
ResetConfig_RegenAmount();
ResetConfig_RegenIntervalSeconds();
ResetConfig_StaminaPerUse();
```

Chưa hiểu nữa thì xem scene demo nhé.

## Danh sách đầy đủ API

### `StaminaManager`
#### `Thường dùng`
-   `void Register(IStaminaManagerCustom custom)`: Để đăng ký `IStaminaManagerCustom` của bạn.
-   `bool Registed()`: Đã đăng ký `IStaminaManagerCustom` chưa.
-   `void LoadData(string staminaId, StaminaData staminaData = null)`: Load Data của người chơi vào.
-   `StaminaData GetStaminaData(string staminaId = "")`: Lấy StaminaData
-   `int GetStaminaQuantity(string staminaId = "", bool includeCache = false)`: Lấy số lượng stamina hiện tại
-   `int GetStaminaCacheCount(string staminaId = "")`: Lấy số lượng stamina đã cache
-   `int GetMaxStamina(string staminaId = "")`: Lấy giá trị stamina tối đa
-   `bool IsMaxStamina(string staminaId = "", bool includeCache = false)`: Đã đầy stamina chưa
-   `bool IsUnlimitedStamina(string staminaId = "")`: Có đang được dùng stamina vô hạn không
-   `double SecondsLeftUntilNextRegen(string staminaId = "")`: Lấy thời gian còn lại (giây) cho tới lần hồi stamina kế tiếp
-   `double UnlimitedStaminaSecondsLeft(string staminaId = "")`: Lấy thời gian còn lại (giây) của stamina vô hạn
-   `bool CanUseStamina(string staminaId = "", int staminaNeeded = -1)`: Có thể dùng stamina hay không (Đủ stamina để dùng, hoặc đang trong thời gian vô hạn stamina)
-   `void UseStamina(string staminaId = "", int staminaPerUse = -1)`: Sử dụng stamina. Hàm này thường được gọi khi play game, sau khi đã gọi hàm CanUseStamina để kiểm tra
-   `void ReleaseCacheStamina(string staminaId = "")`: Cộng lại cache stamina vào dữ liệu của người chơi. Hàm này thường được gọi sau khi người chơi thắng màn chơi, và cần trả lại số stamina đang giữ của người chơi
-   `void ClearCacheStamina(string staminaId = "")`: Xóa cache stamina. Hàm này thường được gọi sau khi người chơi thua, số stamina đang tạm giữ của người chơi sẽ bị xóa bỏ.
-   `void IncreaseStamina(int quantity, string staminaId = "", bool allowOverMax = false)`: Tăng stamina. Hàm này dùng để cộng trực tiếp stamina vào dữ liệu của người chơi, thường được gọi khi nhận thưởng hoặc mua thành công.
-   `void AddUnlimitedStaminaTime(int seconds, string staminaId = "")`: Tăng thời gian của "Vô hạn stamina". Trong thời gian này, số stamina sẽ là vô hạn.
-   `void ClampStamina_0_Max(string staminaId = "")`: Giới hạn lại giá trị của stamina trong khoảng từ 0 đến Max.

#### `Liên quan đến config`
-   `int GetMaxStamina(string staminaId = "")`: Lấy giá trị stamina tối đa
-   `int RegenAmount(string staminaId = "")`: Mỗi lần hồi bao nhiêu stamina
-   `int RegenIntervalSeconds(string staminaId = "")`: Thời gian đợi mỗi lần hồi
-   `int StaminaPerUse(string staminaId = "")`: Số stamina mỗi lần sử dụng

-   `void SetNewConfig_MaxStamina(int newValue, string staminaId = "")`: Set config mới
-   `void SetNewConfig_RegentAmount(int newValue, string staminaId = "")`: Set config mới
-   `void SetNewConfig_RegenIntervalSeconds(int newValue, string staminaId = "")`: Set config mới
-   `void SetNewConfig_StaminaPerUse(int newValue, string staminaId = "")`: Set config mới

-   `void ResetConfig_MaxStamina(string staminaId = "")`: Reset về config gốc
-   `void ResetConfig_RegenAmount(string staminaId = "")`: Reset về config gốc
-   `void ResetConfig_RegenIntervalSeconds(string staminaId = "")`: Reset về config gốc
-   `void ResetConfig_StaminaPerUse(string staminaId = "")`: Reset về config gốc

## Chi tiết

### Cơ chế cần hiểu để sử dụng hiệu quả:
- Giả sử user cần 1 stamina để chơi.
- Khi User bấm play, tôi sẽ cache 1 stamina lại ở hệ thống, và trừ thẳng 1 stamina ở data của user.
- Nếu User thắng, tôi sẽ trả lại họ (gọi `StaminaManager.ReleaseCacheStamina()`).
- Nếu User thua hoặc thoát level, tôi sẽ xóa cache (gọi `StaminaManager.ClearCacheStamina()`).

Cơ chế này nhằm mục đích nếu người dùng đang chơi và kill app đi, họ sẽ mất stamina đang được cache lại.

Nếu game của bạn luôn trừ stamine khi play và không trả lại (kiểu dù thắng hay thua vẫn luôn mất), thì không cần gọi 2 hàm đó lúc thắng và thua.

### Custom các thông số cơ bản trong ScriptableObject
- Mở `Falcon -> Module -> Lives -> Config` để mở ScriptableObject.
- Các giá trị có thể tùy chỉnh:
  - `staminaId`: định danh nếu có nhiều hệ thống stamina.
  - `maxStamina`: giá trị tối đa.
  - `startStamina`: giá trị khởi tạo ban đầu.
  - `regenAmount`: mỗi lần hồi bao nhiêu stamina.
  - `regenIntervalSeconds`: thời gian hồi mỗi lần (giây).
  - `staminaPerUse`: số stamina mặc định khi sử dụng.
  - `runInBackground`: có hồi stamina khi game tắt không.

### Thay đổi cách SaveLoad / GetDateTime
- Custom hàm `SaveData`, `SaveNewConfig`, `GetDateTimeNow` trong `CustomStaminaManager_ByUser.cs`.
- Load data đang thực hiện trong `AutoLoadStaminaConfigAfterStart.cs`. Có thể đổi cách load, thời điểm load.

### Tạo nhiều hệ thống Stamina
Ví dụ: Game cần nhiều hệ thống như `Lives`, `Energy`, ...

- Tạo thêm ScriptableObject Config với `staminaId` mới (VD: `Energy`).
- Thêm vào `CustomStaminaManager_ByUser` (`staminaId` mới, bổ sung thêm vào hàm `SaveData` cho đủ).
- Viết thêm phần LoadData cho `staminaId` mới bằng hàm `LoadData(staminaId, staminaData);`
- Tạo thêm `StaminaBar`, `RefillPopup` tương ứng (nhớ điền đúng `staminaId`). 
- Module hỗ trợ đa hình, `StaminaBar` và `RefillPopup` có thể override cách khác nếu muốn (VD Lives có class `RefillLivesPopup`, thì loại mới bạn tạo một cái mới kế thừa class `RefillStaminaPopup_Virtual`, sau đó chọn lại ở prefab).
- Tạo class mới tương tự `LivesData.cs` và `LivesNewConfig.cs` (nhớ không được trùng key) nếu dùng module `AccountData` và `GameData` của Falcon.
- Các API bạn gọi trước đây không truyền vào staminaId, hệ thống sẽ tự lấy Id mặc định. Nhưng giờ bạn có nhiều loại stamina, thì nếu muốn gọi API với loại stamina mới thì cần truyền đúng staminaId. VD:
```csharp
`if (StaminaManager.CanUseStamina(CustomStaminaManager_ByUser.STAMINA_ID_TYPE_2))
     StaminaManager.UseStamina(CustomStaminaManager_ByUser.STAMINA_ID_TYPE_2);`
```

## Lỗi thường gặp
- Quên hoặc tích thừa includeCache trong prefab StaminaBar, RefillPopup (Dẫn đến hiển thị thừa/thiếu). Cần tích/bỏ tích cho các trường hợp khác nhau sao cho phù hợp.