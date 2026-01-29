# Module @Module_UI_Profile

## Tổng quan
- **Tên:** `Module_UI_Profile`
- **Giới thiệu:** Cung cấp giải pháp để hiển thị thông tin của một người chơi và có thể chỉnh sửa thông tin nếu người chơi đó.
- **Các thành phần chính:**
    - `UIProfileWrapper` : API tĩnh để xử lý một số chức năng.
    - `UIPopupProfile`: Popup hiển thị thông tin.
    - `UIPopupEditProfile`: Popup chỉnh sửa thông tin.
    - `UIPrefabProfileCustomize`: Component giúp định nghĩa prefab index.
    - `FGameDataProfile`: Cấu trúc dữ liệu 1 người chơi.
    - `FGameDataProfileWrapper`:  API tĩnh xử lý dữ liệu 1 người chơi.

## Quick Start
    - Sử dụng đường dẫn editor: "Falcon/Modules/UI/Profile/Assets" để Import Assets cho phần này.

## Chi tiết

### UIProfileWrapper

Để lấy danh sách index Inventory đang sở hữu, sử dụng Event Bus theo mẫu code dưới đây.

```csharp
public static List<int> Avatars => _avatars;
public static List<int> Frames => _frames;
public static List<int> Badges => _badges;
public static List<int> StyleNames => _styleNames;
```

Cung cấp 4 funtion để kiểm tra nhanh loại vật phẩm (Inventory) đó có thể sử dụng hay không.

```csharp
/// <summary>
/// Kiểm tra avatar đã mở khóa chưa, bao gồm cả avatar mặc định và đã unlock.
/// </summary>
public static bool IsAvatarUnlocked(int id)
{
    return _avatars.Contains(id) || _listAvatarDefault.Contains(id);
}

/// <summary>
/// Kiểm tra frame đã mở khóa chưa, bao gồm cả frame mặc định và đã unlock.
/// </summary>
public static bool IsFrameUnlocked(int id)
{
    return _frames.Contains(id) || _listAvatarFrameDefault.Contains(id);
}

/// <summary>
/// Kiểm tra badge đã được mở khóa chưa.
/// </summary>
public static bool IsBadgeUnlocked(int id)
{
    return _badges.Contains(id);
}

/// <summary>
/// Kiểm tra style name đã được mở khóa chưa.
/// </summary>
public static bool IsStyleNameUnlocked(int id)
{
    return _styleNames.Contains(id);
}
```

Lấy file cấu hình.
Lấy danh sách index Avatar mặc định.
Lấy danh sách index Frame mặc định.

```csharp
public static UIProfileConfig UIProfileConfig => _uiProfileConfig;
public static List<int> ListAvatarDefault => _listAvatarDefault;
public static List<int> ListAvatarFrameDefault => _listAvatarFrameDefault;
```

### UIPopupProfile

Sử dụng EventBus Helper và UI_Core để hiển thị UIPopup Profile và Edit Profile.

``` csharp
public const string EVENT_OPEN_UI = "falcon.modules.ui.profile_open";
public const string EVENT_CLOSE_UI = "falcon.modules.ui.profile_close";
public const string EVENT_OPEN_UI_MINE = "falcon.modules.ui.profile_open_mine";

GameEvent<int>.Register(Const.EVENT_OPEN_UI, code =>
{
    UIWrapper.OpenPopup(Const.POPUP_PROFILE, p =>
    {
        p.GetComponent<UIPopupProfile>().UpdateUI(code);
    });
}, null);

GameEvent<int>.Register(Const.EVENT_OPEN_UI_MINE, obj =>
{
    UIWrapper.OpenPopup(Const.POPUP_PROFILE, p =>
    {
        p.GetComponent<UIPopupProfile>().UpdateUI(AccountManager.Instance.Code);
    });
}, null);

GameEvent<int>.Register(Const.EVENT_CLOSE_UI, obj => UIWrapper.ClosePopup(Const.EVENT_OPEN_UI_MINE), null);
```

Khi gửi sự kiện hay kèm theo code (id) của người chơi đó.

### UIPopupEditProfile

Từ phiên bản v1.0.12. Đang chỉ hỗ trợ chỉnh sửa 2 loại đó là Avatar và Frame.
Tuy nhiên, có thể tự thêm rất dễ dàng nhiều loại khác, dựa vào cấu trúc code và prefab.

#### Hưỡng dẫn nhanh để thêm loại mới

Duplicate hoặc chỉnh sửa prefab UIPopup_EditProfile.

Bước 1:
``` csharp
[Header("Tabs")]
public List<Button> btnTabs;
public List<Tabs> tabs;
```
Phía Inspector sẽ tạo thêm các game object tương ứng sau đó kéo vào List Tab.

Bước 2:
``` csharp
public UISelectAvatar uISelectAvatar;
public UISelectAvatarFrame uiSelectFrame;
//Add code
```
Tạo thêm các class rồi thêm vào phía dưới. Ví dụ UISelectBadge, UISelectStyleName,...

Ví dụ cấu trúc UISelectAvatar:
``` csharp
public class UISelectAvatar : LoopListViewManager
{
    public int CurrentIndex => _currentIndex;

    private UIPopupEditProfile _manager;
    private int _currentIndex;

    public void ChangeIndex(int index)
    {
        //Cache
        _currentIndex = index;

        _manager.avatar.SendMessage("ActiveItem", index);
        RefreshAllShowItem();
    }

    public void UpdateUI(UIPopupEditProfile manager)
    {
        //Cache
        _manager = manager;
        _currentIndex = FGameDataProfileWrapper.AvatarId();

        Setup(InventoryWrapper.ListAvatarDefault.Count);
        MoveToIndex(_currentIndex);
        RefreshListView();
    }

    protected override void SetItemData(Transform item, int itemIndex)
    {
        var itemScript = item.GetComponent<UISelectAvatarItem>();
        itemScript.SetItemData(InventoryWrapper.ListAvatarDefault[itemIndex], this);
    }
}
```
Vì chúng ta không có các avatar mới và luôn cố định số lượng. Nên sẽ lấy thẳng index của các avatar mặc định.
Sử dụng Inventory để lấy danh sách avatar mặc định.

### UIPrefabProfileCustomize

Đây là 1 component để định nghĩa loại index này sẽ tương ứng với 1 transform.
Trong thư mục Prefabs/Inventory có tạo sẵn 2 prefab List_Avatar, List_Frame có chưa có component này.

Ví dụ cấu trúc file:
List_Avatar
    avatar (facebook)
    avatar (0)
    avatar (1)
    avatar (2)
    ...

Chúng ta sẽ phải fix sẵn các loại ở trong prefab này. 1 index tương ứng 1 game object.
Sau đó kéo vào biến items trong UIPrefabProfileCustomize.

```csharp
public class UIPrefabProfileCustomize : MonoBehaviour
{
    public List<Item> items = new();

    [Serializable]
    public class Item
    {
        public int id;
        public Transform transform;
    }

    public void ActiveItem(int id)
    {
        ///...
    }

    public Transform GetItem(int id)
    {
        ///...
    }

    public List<Item> GetListItem()
    {
        ///...
    }
}
```

#### ActiveItem
Index nào được mở, các index khác sẽ ẩn hết đi.

#### GetItem
Trả về Transform của index đó.

#### GetListItem
Lấy danh sách index để tự xử lý.

### FGameDataProfile

```csharp
[FGameDataType("profile")]
public class FGameDataProfile : FGameData<FGameDataProfile>
{
    public int avatarId = 0;
    public int frameId = 0;
    public int badgeId = 0;
    public int styleNameId = 0;
    public string playerName = $"Player_{Random.Range(1000, 9999)}";
    public string avatarUrl = "";
}
```
Đây là cấu trúc dữ liệu của 1 người chơi.

### FGameDataProfileWrapper

API tĩnh để xử lý nhanh FGameDataProfile.
Mô tả chi tiết bên trong class.

```csharp
public static class FGameDataProfileWrapper
{
    /// <summary>
    /// Lấy tên người chơi hiện tại.
    /// </summary>
    public static string Name() => FGameDataProfile.Instance.playerName;

    /// <summary>
    /// Lấy ID avatar hiện tại của người chơi.
    /// </summary>
    public static int AvatarId() => FGameDataProfile.Instance.avatarId;

    /// <summary>
    /// Lấy ID khung avatar hiện tại của người chơi.
    /// </summary>
    public static int FrameId() => FGameDataProfile.Instance.frameId;

    /// <summary>
    /// Lấy ID badge hiện tại của người chơi.
    /// </summary>
    public static int BadgeId() => FGameDataProfile.Instance.badgeId;

    /// <summary>
    /// Lấy ID style name hiện tại của người chơi.
    /// </summary>
    public static int StyleNameId() => FGameDataProfile.Instance.styleNameId;

    /// <summary>
    /// Lấy đường dẫn ảnh avatar (nếu có) của người chơi.
    /// </summary>
    public static string AvatarUrl() => FGameDataProfile.Instance.avatarUrl;

    /// <summary>
    /// Thay đổi tên người chơi.
    /// </summary>
    /// <param name="name">Tên mới</param>
    public static void ChangeName(string name)
    {
        if (string.IsNullOrEmpty(name)) return;
        FGameDataProfile.Instance.playerName = name;
    }

    /// <summary>
    /// Thay đổi avatar của người chơi theo ID.
    /// </summary>
    /// <param name="id">ID avatar mới</param>
    public static void ChangeAvatarId(int id)
    {
        FGameDataProfile.Instance.avatarId = id;
    }

    /// <summary>
    /// Thay đổi khung avatar của người chơi theo ID.
    /// </summary>
    /// <param name="id">ID khung mới</param>
    public static void ChangeFrameId(int id)
    {
        FGameDataProfile.Instance.frameId = id;
    }

    /// <summary>
    /// Thay đổi badge của người chơi theo ID.
    /// </summary>
    /// <param name="id">ID badge mới</param>
    public static void ChangeBadgeId(int id)
    {
        FGameDataProfile.Instance.badgeId = id;
    }

    /// <summary>
    /// Thay đổi style name của người chơi theo ID.
    /// </summary>
    /// <param name="id">ID style name mới</param>
    public static void ChangeStyleNameId(int id)
    {
        FGameDataProfile.Instance.styleNameId = id;
    }

    /// <summary>
    /// Cập nhật đường dẫn ảnh avatar (nếu dùng ảnh từ mạng xã hội).
    /// </summary>
    /// <param name="url">URL avatar</param>
    public static void ChangeAvatarUrl(string url)
    {
        FGameDataProfile.Instance.avatarUrl = url;
    }

    /// <summary>
    /// Lưu dữ liệu hồ sơ người chơi và gửi lên server.
    /// </summary>
    public static void Save()
    {
        FGameDataProfile.Instance.Save();
        FGameDataProfile.Instance.UpdateToServer();
    }
}
```

Ngoài ra còn sử dụng EventBus Helper để lấy các giá trị trong FGameDataProfile nếu không muốn reference tới module.
```csharp
public static class FGameDataProfileWrapper
{
    [RuntimeInitializeOnLoadMethod]
    internal static void Init()
    {
        GameEvent<string>.Register("falcon.modules.ui.profile_req", name =>
        {
            var fieldValue = GameDataUtils.GetFieldValueByName(FGameDataProfile.Instance, name);
            GameEvent<(string name, object field)>.Emit("falcon.modules.ui.profile_rsp", (name, fieldValue));
        }, null);
    }
}
```
Tên event "falcon.modules.ui.profile_req". Truyền vào tên của biến đó.
Ví dụ: 
Để lấy avatarId và frameId của người chơi.

```csharp
GameEvent<(string name, object field)>.Register("falcon.modules.ui.profile_rsp", data =>
{
    switch (data.name)
    {
        case "avatarId":
            avatar.SendMessage("ActiveItem", (int)data.field);
            break;
        case "frameId":
            frame.SendMessage("ActiveItem", (int)data.field);
            break;
    }

    //Clear Rsp
    GameEvent<(string name, object field)>.UnregisterAll("falcon.modules.ui.profile_rsp");
}, this);

GameEvent<string>.Emit("falcon.modules.ui.profile_req", "avatarId");
GameEvent<string>.Emit("falcon.modules.ui.profile_req", "frameId");
```

## Lưu ý:
- Nên duplicate code, prefab trong module ra thư mực riêng. Không được phép chỉnh sửa trực tiếp.
- Những file mẫu trong Import Assets. Có thể sử dụng nó và kéo về thư mục riêng để tùy chỉnh. 
- Khi cập nhật module mới nhất, sẽ không ảnh hưởng tới file Import Assets. Tuy nhiên khi lấy Import Assets mới nhất
có thể sẽ bị cảnh báo ghi đè file, do trùng GUID.
- Nếu sửa code, prefab trong module có thể sẽ làm module hoạt động sai hoặc mất code.
Cần phải kế thừa hoặc tạo riêng.
