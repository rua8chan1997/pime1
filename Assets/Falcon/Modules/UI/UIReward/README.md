# Module @Module_UI_Reward

## Tổng quan
- **Tên:** `Module_UI_Reward`
- **Giới thiệu:** Cung cấp giải pháp hiển thị phần thưởng.
- **Các thành phần chính:**
    - `UIReward`: API tĩnh để quản lý mở thưởng

## Quick Start
    - Sử dụng đường dẫn editor: "Falcon/Modules/UI/Reward/Assets" để Import Assets cho phần này.
    - Bên trong thư mục Addressable/Prefabs có file UIReward
    - UIReward Cần phải kéo vào scene hoặc sinh ra tự động (Sử dụng: Instantie, Addressable,...).

## Chi tiết

**Lưu ý: chỉ xử lý phần hiển thị hình ảnh, còn phần cộng phần thưởng đã phải thực hiện trước đó !!!**

Sử dụng Event Bus:

**Tên Event**
private const string EVENT_ENTRY_LIST = "falcon.modules.ui.reward_entry_list";
private const string EVENT_ENTRY_CHEST = "falcon.modules.ui.reward_entry_chest";
private const string EVENT_ENTRY_SPAWN = "falcon.modules.ui.reward_entry_spawn";

EVENT_ENTRY_LIST : Hiển thị toàn bộ danh sách các phần thưởng có thể nhận, dạng FullScreen. Người dùng phải chạm vào màn hình.
Giới hạn 12 phần thưởng 1 trang, nếu phần thưởng lớn hơn 12 thì sẽ chia làm nhiều trang.

EVENT_ENTRY_CHEST : Rương nhảy ra từ vị trí A -> vị trí B, sau đó người chơi chạm vào màn hình mở rương. Sau đó, hiển thị toàn bộ danh sách các phần thưởng có thể nhận, dạng FullScreen.

EVENT_ENTRY_SPAWN : Hiển thị toàn bộ phần thưởng, tuy nhiên chúng chỉ hiện và đặt tại vị trí sinh ra. Sử dụng Tween để custom chuyển động.
Sau một khoảng thời gian sẽ tự biến mất.

**Hiện tại đang hỗ trợ 2 loại chính trên, tuy nhiên có thể tự mở rộng bằng cách code thêm các loại khác**

**Kiểu dữ liệu**

UIReward lắng nghe các event bus sau:

```csharp
GameEvent<(List<(string id, long value)> rewards, string title, string description)>.Register(EVENT_ENTRY_LIST, CreateEntryList, this);
GameEvent<(List<(string id, long value)> rewards, Transform target)>.Register(EVENT_ENTRY_SPAWN, CreateEntrySpawn, this);
```

Sử dụng Tuple:
///
EVENT_ENTRY_LIST: (List<(string id, long value)> rewards, string title, string description)
rewards: danh sách phần thưởng, gồm id và giá trị (thường là int hoặc long time)
title: tiêu đề
description: mô tả phía dưới tiêu để
///

///
EVENT_ENTRY_SPAWN: (List<(string id, long value)> rewards, Transform target)
rewards: (tương tự)
target: transform của vị trí nó sẽ sinh ra. Ví dụ: bấm vào nút claim ở ô phần thưởng, thì sẽ truyền vào transform ô phần thưởng.
///

Ví dụ:
private void Test_List()
{
    var fakeReward1 = new List<(string id, long value)>
    {
        ("gold", 2000),
        ("booster_hammer", 1),
        ("booster_freeze", 2),
        ("booster_big_rocket", 3),
        ("unlimited_live", 43200000),
    };

    var fakeReward2 = new List<(string id, long value)>
    {
        ("gold", 200),
        ("booster_hammer", 1),
        ("booster_freeze", 2),
        ("booster_big_rocket", 3),
        ("unlimited_live", 43200000),
        ("gold", 200),
        ("booster_hammer", 1),
        ("booster_freeze", 2),
        ("booster_big_rocket", 3),
        ("unlimited_live", 43200000),
        ("gold", 200),
        ("booster_hammer", 1),
        ("booster_freeze", 2),
        ("booster_big_rocket", 3),
        ("unlimited_live", 43200000),
        ("gold", 200),
        ("booster_hammer", 1),
        ("booster_freeze", 2),
        ("booster_big_rocket", 3),
        ("unlimited_live", 43200000),
    };

    var des = Random.Range(0, 100) >= 50 ? "Claim your reward!" : "God's Slayer!";
    var fakeReward = Random.Range(0, 100) >= 50 ? fakeReward1 : fakeReward2;
    GameEvent<(List<(string id, long value)> rewards, string title, string description)>.Emit(EVENT_ENTRY_LIST, (fakeReward, "Congratulation!", $"I am Batman! \n {des}"));
}

private void Test_Spawn()
{
    var fakeReward = new List<(string id, long value)>
    {
        ("gold", 100),
        ("booster_hammer", 1),
        ("booster_freeze", 2),
        ("booster_big_rocket", 3),
    };
    GameEvent<(List<(string id, long value)> rewards, Transform target)>.Emit(EVENT_ENTRY_SPAWN, (fakeReward, transform));
}

### Lưu ý
- Phải truyền đúng cấu trúc dữ liệu trên mà event bus đăng ký, thì mới hiển thị được
- Có thể spam event nhiều lần, nó sẽ tự mở lần lượt