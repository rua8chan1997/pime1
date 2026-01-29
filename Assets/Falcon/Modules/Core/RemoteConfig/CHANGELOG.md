## 1.1.1
- Không update remoteConfig khi không có mạng
----------------------------------


## 1.1.0
- Thay đổi theo cấu trúc Devkit mới
----------------------------------


## 1.0.9
- Disable FDataPool
----------------------------------


## 1.0.8
- Dùng repeatAction để đồng bộ SaveLoadLibPool mỗi 5p
----------------------------------


## 1.0.7
- Chuyển SaveLoadLibPool tới folder Config
- Trừu tượng hóa ConfigRepo với IFConfigRepository để hỗ trợ việc thay thế
- Thêm creator header cho 1 số file còn thiếu
----------------------------------


## 1.0.6
Thêm class FConfig như 1 cơ chế để thực hiện lấy config try catch
----------------------------------


## 1.0.5
- Thêm FAbTestCustomInfo để inject các thông tin về abTest vào user param
- Chuyển FConfigInitService sang dùng FCentralUserParamService chứ không tạo user param độc lập nữa
----------------------------------


## 1.0.4
- update lại SaveLoadLibPool do không implement ITerminal nên không lưu dữ liệu
- update lại FConfigInitService để try catch lại việc gọi callback
----------------------------------


## 1.0.3
*format lại REAME.md theo template chung
*thêm author doc vào 1 số file còn thiếu
----------------------------------