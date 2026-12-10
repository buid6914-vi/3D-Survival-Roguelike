# 3D Survival Roguelike (Unity Prototype)

Dự án game sinh tồn 3D theo làn sóng (wave-based roguelike) phát triển bằng Unity và C#, tập trung vào tối ưu hóa hiệu năng thời gian thực, quản lý bộ nhớ và kiến trúc hướng dữ liệu (Data-driven).

 **Chơi thử trực tiếp (WebGL):** [Chơi trên Itch.io](https://buid6914-vi.itch.io/3d-survival-roguelike)  



##  kỹ thuật & Kiến trúc hệ thống

 - Hệ thống Object Pooling:** Xây dựng cơ chế tái sử dụng đối tượng (`ObjectPool`, `PooledObject`) cho hàng trăm thực thể hoạt động cùng lúc (đạn, quái, VFX) nhằm loại bỏ việc cấp phát/hủy bộ nhớ liên tục, giảm áp lực lên Garbage Collector (GC) và giữ FPS luôn ổn định.
 - Bản đồ vô tận (Grid-snapping / Treadmill):** Phát triển thuật toán tự động dịch chuyển và tái sử dụng các ô mặt sàn dựa trên tọa độ của người chơi thay vì sinh thêm địa hình mới, giúp tiết kiệm tài nguyên CPU và bộ nhớ.
 - Hệ thống Wave hướng dữ liệu (Data-driven):** Tách biệt hoàn toàn dữ liệu cấu hình đợt quái khỏi logic xử lý (`WaveManager`, `EnemySpawner`), cho phép Game Designer dễ dàng thêm wave mới và cân bằng độ