## 1.1.8
- Thêm valueBefore vào ExtendResourceLog
----------------------------------


## 1.1.7
- Add FParam
----------------------------------


## 1.1.6
- Log thêm Retention lên server khi utc day thay đổi, phục vụ việc tính UTC Retention về sau
- Thêm tham số otherMeta cho PuzzleLevelLog
----------------------------------


## 1.1.5
- Thay đổi theo cấu trúc Devkit mới
- Sửa lại bug trong FunnelLogService
----------------------------------


## 1.1.4
- Disable UnsentLogRepository
----------------------------------


## 1.1.3
- Thêm 1 số log phái sinh
- Chỉnh lại phầm log exception trong LogSendService.SendBatch
----------------------------------


## 1.1.2
- Điều chỉnh lại logic log Retention
----------------------------------


## 1.1.1
- Thêm log PuzzleLevelLog, đợi bên module level triển khai
----------------------------------


## 1.1.0
- Đẩy LogIoStatisticService về cuối AppPauseLogCollector;
- Sửa bug LevelLogService tính failCount sai
----------------------------------


## 1.0.9
- Sửa lại lỗi của LogIoStatisticService
- Đồng bộ thời gian với ITimeRepository
----------------------------------


## 1.0.8
- Tối ưu lại luồng gọi và lưu log khi pause game
- Chỉnh lại các hàm update dữ liệu các InfoRepository khi gọi log
----------------------------------


## 1.0.7
- Thêm AnalyticConfig.fBatchLogSendSec
- Thêm hàm SendNow() cho log để gửi log ngay lập tức dùng thread phụ
----------------------------------


## 1.0.6
- AFalconLog thay apiId bằng logTypeCreateId, và thêm logTypeSendId, createdDateLocal để track kỹ hơn việc tạo và gửi log
- BaseLogDecorService sang dùng FCentralUserParamService chứ không tạo user param độc lập nữa
- Điều chỉnh logic của SessionCheckService và BannerLogService để tránh bị mất Session log và Banner Ad log
----------------------------------


## 1.0.5
- Update lại UnsentLogRepository để try-catch lại dữ liệu lưu trong queue
----------------------------------


## 1.0.4
- Tái cấu trúc REAME.md theo template chung
----------------------------------