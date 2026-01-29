
# Module `FalconAnalytics`

## Tổng quan

* **Tên:** `FalconAnalytics`
* **Giới thiệu:** Module thu thập, quản lý và phân tích hành vi người chơi trong game. Hỗ trợ ghi log theo chuẩn, log tự động, và log tùy chỉnh nhằm phục vụ cho hệ thống phân tích dữ liệu lớn.
* **Các thành phần chính:**
  * `AFalconLog`: Lớp cơ sở chuẩn hóa cấu trúc các log.
  * Các hàm log thủ công: Ghi nhận sự kiện như level, quảng cáo, funnel, v.v.
  * Hệ thống log tùy chỉnh: Tự tạo lớp log phù hợp nhu cầu riêng biệt.

---

## Quick Start

### 1. Ghi log cơ bản

Gọi các hàm log thủ công để ghi lại thông tin game:
### `Các log có sẵn`
Hiện API đang cung cấp 8 log thống kê thủ công là:

* `FLevelLog`: thống kê các level trong game.
* `FInAppLog`: thống kê chỉ số nạp của người chơi.
* `FAdsLog`: thống kê chỉ số xem quảng cáo của người chơi.
* `FResourceLog`: thống kê các chỉ số tài nguyên mà người chơi nhận được trong game.
* `FSessionLog`: thống kê khoảng thời gian chơi game của người chơi.
* `FFunnelLog`: thống kê theo biểu đồ phễu, được thiết kế phân cấp người chơi theo 1 tính chất bất kỳ.
* `FPropretyLog` : thống kê động các sự kiện/tính năng/vật phẩm người chơi đã mở khóa, được thiết kế để người chơi tự định nghĩa biểu đồ động thống kê tính năng bất kỳ.
* `FEventLog` : thống kê các sự kiện khác trong game mà các hàm log khác chưa thống kê.

Đồng thời có 2 log được thực hiện tự động là:
* RetentionLog: thống kê retention của người chơi.
* UserTotalTimeLog: thống kê tổng thời gian chơi game của người chơi mỗi lần chơi.

```csharp
new FLevelLog(50, "hard", LevelStatus.fail, TimeSpan.FromMinutes(6), 9).Send()
new FInappLog("pack_gem_20usd", 30.99m, "USD", "Level_45", "GPA.330...528").Send()
new FAdLog(AdType.reward, "Video_Revival", "BID", "PH", 0.001876, "admob", "IronSrc", 15, 16.57).Send()
```

### 2. Gửi log tùy chỉnh

Tạo và gửi một log tuỳ chỉnh:

```csharp
[Serializable]
public class MyCustomLog : AFalconLog {
    public string action;
    public int value;
}

var log = new MyCustomLog {
    action = "SpecialEvent",
    value = 99
};

log.Send();
```

---

## Danh sách đầy đủ API



### `AFalconLog`

* Kế thừa từ `PlainLog`, chứa các thông tin chuẩn như `apiId`, `uuid`, `time`, ...
* Các lớp log con kế thừa từ đây sẽ tự động được xử lý bởi `BaseLogDecorService`.

### `SessionCheckService`

* `Init()`: Khởi tạo kiểm tra phiên chơi.
* `OnPostStop()`: Ghi lại thời gian chơi cuối cùng trước khi dừng game.
* Tự động gửi `RetentionLog` và `UserTotalTimeLog`.

### `AnalyticsLogService`

* `LogLevelStart(levelId)`: Log bắt đầu level.
* `LogInAppPurchase(productId, price)`: Log giao dịch mua hàng.
* `LogAdWatched(adId)`: Log người dùng xem quảng cáo.
* `LogFunnelStep(stepName)`: Log tiến trình phễu (funnel).
* `LogResourceChange(type, amount)`: Log thay đổi tài nguyên.
* `LogSessionStart()`: Log bắt đầu phiên chơi.
* `LogCustomProperty(key, value)`: Log thuộc tính tùy chỉnh.
* `LogEvent(eventName)`: Log sự kiện tùy chỉnh.

---

## Chi tiết
---
Tham khảo tại link https://falcon-game-studio.gitbook.io/falcon-bigdata-1/vietnamese/falcon-analytics/1.-cac-ham-log-co-ban
