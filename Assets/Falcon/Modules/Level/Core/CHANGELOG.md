## 1.2.9
- Thiết lập param cho CSLevelResult trùng với CSLevelStart
----------------------------------


## 1.2.8
- Thêm param vào PuzzleLevelLog
----------------------------------


## 1.2.7
- fix lỗi nullpointer
----------------------------------


## 1.2.6
- Support AB Testing bằng Server Logic
----------------------------------


## 1.2.5
- Sửa lỗi gửi các bản tin CSLevelXXX trước khi Login
----------------------------------


## 1.2.4
- Đổi FLevelLog thành PuzzleLevelLog
----------------------------------


## 1.2.3
- try cache lỗi từ ILevelProvider
----------------------------------


## 1.2.2
- Chuẩn hoá ký tự xuống dòng trước khi mấy MD5
----------------------------------


## 1.2.1
- Thêm tham số vào CSLevelResult
----------------------------------


## 1.2.0
- Tối ưu performance
----------------------------------


## 1.1.9
- Thêm class LevelCompressor để nén level text
----------------------------------


## 1.1.8
- Bỏ GetLevelDifficulty(int level) trong IFLevelProvider
----------------------------------


## 1.1.7
- Bỏ hàm GetLevelParam(int level), thay bằng hàm GetLevelParam(string levelData) trong IFLevelProvider
----------------------------------


## 1.1.6
- fix log level_start
----------------------------------


## 1.1.5
- Thêm log action khi vào chơi level
----------------------------------


## 1.1.4
- fix lỗi save difficulty
----------------------------------


## 1.1.3
- Thêm startCurrentLevel = true || false vào LevelData để kiểm tra level đã start hay chưa
----------------------------------


## 1.1.2
- Xoá level mà server trả về trước đó trên Client, nếu truyền về giá trị nội dung rỗng
----------------------------------


## 1.1.1
- Send LevelLog
----------------------------------


## 1.1.0
- Truyền thêm các tham số lên Server cho onLevelResult
----------------------------------


## 1.0.22
- thêm total score vào level result
----------------------------------


## 1.0.21
- đăng ký sự kiện lắng nghe để trả về level hiện tại cho các module khác
----------------------------------


## 1.0.20
- Thêm levelParam vào CSLevelStart để gửi lên Server
----------------------------------


## 1.0.19
Thêm log level
----------------------------------


## 1.0.18
log funnel
----------------------------------


## 1.0.17
Thêm hàm public int[] GetAllLevels() trả về mảng các level đã được tải từ Server về, theo thứ thự tăng dần, Ví dụ: [1,3,6,7,8,12,15,17]
----------------------------------


## 1.0.16
Thêm Force Play Level, để test bất kỳ level nào trên CMS
----------------------------------