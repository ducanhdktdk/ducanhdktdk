# SCADA-CJ2M Conveyor Weighing System Plan v1.0

## 1. Muc tieu

Xay dung he thong SCADA WPF chay tren Windows 11 Pro cho ung dung bang tai cap lieu va can bang tai. He thong giao tiep PLC Omron CJ2M-CPU32 qua Ethernet hoac RS485, trong do MVP uu tien FINS/TCP truoc.

He thong phai chay 24/7, PLC van tu van hanh an toan khi SCADA tat hoac loi. SCADA co quyen doc/ghi vung nho PLC, giam sat trang thai thiet bi, hien thi can, ghi su kien, hien thi alarm, xuat/in bao cao Excel va phan quyen nguoi dung.

Workflow chia viec cho cac agent nam tai `docs/AGENT_WORKFLOW.md`. Moi agent phai bam theo plan nay. Moi de xuat cai tien phai duoc trinh bay va thao luan voi chu du an truoc khi implement.

## 2. Pham vi da chot

- Du an that, dung cho bang tai cap lieu va can lieu.
- PLC chinh: Omron CJ2M-CPU32.
- PLC IP: 192.168.250.1.
- Ket noi HMI voi PLC: truc tiep LAN hoac RS485.
- PC HMI: Windows 11 Pro, mot may duy nhat.
- UI: WPF desktop app theo MVVM.
- Database: PostgreSQL.
- Giao thuc can ho tro:
  - FINS/TCP: uu tien MVP.
  - Host Link RS485: phase sau FINS/TCP.
  - Modbus RTU: phase sau, can xac nhan mapping register thuc te.
- Vung nho can doc/ghi linh hoat: CIO, W, H, D.
- Kieu du lieu can ho tro: Bit, Word, Int, UInt, DInt, Real IEEE754 32-bit, BCD, String.
- REAL 32-bit dung word order binh thuong.
- He thong co 5-20 bang tai.
- He thong co 2 can bang tai.
- Khong can nhap setpoint cap lieu tu SCADA trong MVP.
- Du lieu can luu snapshot 3 thoi diem moi ngay, gio cau hinh theo ca.

## 3. Kien truc tong the

```text
ScadaCJ2M.App - WPF MVVM
    |
    | uses
    v
ScadaCJ2M.Core - domain models, interfaces, contracts
    ^
    |
ScadaCJ2M.Plc - PLC drivers
    |-- OmronFinsTcpDriver
    |-- OmronHostLinkSerialDriver
    |-- ModbusRtuDriver

ScadaCJ2M.Infrastructure - PostgreSQL, backup, local buffer
ScadaCJ2M.Reporting - Excel report and print support
```

Nguyen tac quan trong:

- UI khong doc PLC truc tiep.
- Moi lenh doc/ghi PLC di qua `IPlcDriver`.
- Realtime Tag Engine la noi polling PLC, cache gia tri moi nhat va danh dau quality.
- Alarm, event, weighing snapshot va UI cung doc tu realtime cache.
- Khi mat PLC: tu reconnect, khoa lenh ghi, giu gia tri cu, danh dau `Stale`.
- Khi mat DB: van dieu khien duoc PLC, buffer tam, bao loi DB, tu dong bo lai khi DB phuc hoi.

## 4. Module ky thuat

### 4.1 PLC Driver Layer

Muc tieu: tao lop giao tiep PLC co the thay driver ma khong phai sua UI.

Interface chinh: `IPlcDriver`.

Driver theo thu tu uu tien:

1. `OmronFinsTcpDriver`
2. `OmronHostLinkSerialDriver`
3. `ModbusRtuDriver`

FINS/TCP MVP can ho tro:

- Connect/disconnect PLC IP 192.168.250.1 port 9600.
- Doc/ghi word vung CIO, W, H, D.
- Doc/ghi bit cho CIO, W, H.
- Chuyen doi Int, UInt, DInt, Real, BCD, String.
- Timeout, retry, reconnect.
- Khoa write khi mat ket noi.

### 4.2 Tag Configuration

He thong khong hard-code dia chi. Moi tin hieu duoc khai bao thanh tag.

Truong du lieu tag:

- `TagName`
- `DisplayName`
- `MemoryArea`
- `Address`
- `BitIndex`
- `DataType`
- `AccessMode`
- `GroupName`
- `DeviceName`
- `Unit`
- `Scale`
- `Offset`
- `IsActive`
- `IsLogged`
- `Description`

Can co import/export tag de tai su dung cho du an khac.

### 4.3 Realtime Tag Engine

Nhiem vu:

- Polling tag theo chu ky.
- Gom nhom doc PLC de giam request.
- Cache gia tri moi nhat.
- Gan quality: `Good`, `Bad`, `Stale`, `Disconnected`.
- Cap nhat UI qua binding/event.
- Chan lenh write khi connection khong tot.

### 4.4 WPF MVVM UI

Man hinh MVP:

1. Main Overview
   - Tong quan 5-20 bang tai.
   - Trang thai run/stop/fault.
   - Trang thai 2 can.
   - Trang thai PLC/DB.
   - Nut chuyen trang.
2. Alarm Page
   - Popup alarm moi.
   - Danh sach alarm.
   - Luu lich su alarm.
3. Event History Page
   - Login/logout.
   - Start/stop motor.
   - Reset loi.
   - Manual/auto.
   - Mat ket noi PLC/DB.
   - In an, xuat Excel.
   - Su kien can.
4. Weighing Data Page
   - Can tuc thoi.
   - Tong khoi luong.
   - Khoi luong ca.
   - Khoi luong ngay.
5. Report Page
   - Chon thang/nam.
   - Xuat Excel tu template.
   - In truc tiep.
6. Login/User Page
   - Role Admin va Operator.

### 4.5 Alarm Engine

Alarm MVP:

- Loi dong co.
- Day giat dung khan.
- Qua tai can.
- Mat ket noi PLC.
- Mat ket noi DB.
- Analog HiHi.

Quy tac:

- Alarm bit: ON la loi.
- Khong can delay.
- Khong can hysteresis.
- Khong can priority nhieu cap.
- Khong can coi.
- Khong bat buoc ACK trong MVP.
- Neu alarm tu het truoc khi ACK, van luu lich su alarm.

### 4.6 Event Logger

Dung mot bang `EventLog` cho MVP.

Su kien can luu:

- Dang nhap/dang xuat.
- Start/stop motor.
- Reset loi.
- Manual/auto.
- Mat ket noi PLC.
- Mat ket noi DB.
- In bao cao.
- Xuat file Excel.
- Su kien can.

### 4.7 Weighing Snapshot Service

He thong co 2 can bang tai. Moi can can doc:

- Can tuc thoi.
- Tong khoi luong.
- Khoi luong ca.
- Khoi luong ngay.

Mot ngay co 3 ca. Gio ca va gio chot snapshot duoc cau hinh. Vi du ca 1 ket thuc 12:00, co the cau hinh khoang export 12:00-12:10.

### 4.8 Report Excel

Bao cao chi can Excel trong MVP.

- Template thang: `report_thang_nam.xlsx`.
- Moi ngay ghi du lieu ca 1, ca 2, ca 3 vao dong/ngay tuong ung.
- Ho tro bao cao ca, ngay, thang, nam.
- Co in truc tiep tu phan mem.

### 4.9 PostgreSQL, backup va archive

- PostgreSQL la database chinh.
- Backup tu dong ra o cung ngoai.
- Can canh bao dung luong o cung.
- Khi DB lon: archive du lieu cu ra file rieng, tao ky luu tru moi de phan mem van hanh on dinh.
- Khi mat DB: buffer tam event/report, bao loi, tu dong bo lai.

## 5. Database schema de xuat

Bang cau hinh:

- `users`
- `roles`
- `tags`
- `plc_connections`
- `shift_settings`
- `report_templates`

Bang van hanh:

- `event_logs`
- `alarm_events`
- `weighing_snapshots`
- `system_status_logs`
- `pending_buffer_records`

Bang `tags` toi thieu:

```sql
tag_id uuid primary key
tag_name text unique not null
display_name text not null
memory_area text not null
address int not null
bit_index int null
data_type text not null
access_mode text not null
group_name text null
device_name text null
unit text null
scale numeric not null default 1
offset numeric not null default 0
is_active boolean not null default true
is_logged boolean not null default false
description text null
```

Bang `weighing_snapshots` toi thieu:

```sql
snapshot_id uuid primary key
scale_no int not null
shift_no int not null
snapshot_time timestamptz not null
instant_weight numeric not null
total_weight numeric not null
shift_weight numeric not null
day_weight numeric not null
source_quality text not null
created_at timestamptz not null
```

## 6. Roadmap theo phase

### Phase 1 - Project foundation

- Tao solution .NET.
- Tao WPF app MVVM.
- Tao Core, Plc, Infrastructure, Reporting project.
- Tao shell UI va navigation.
- Tao model/interface co ban.

### Phase 2 - FINS/TCP driver MVP

- Implement FINS/TCP connect handshake.
- Implement read/write word.
- Implement read/write bit.
- Implement parse memory area CIO, W, H, D.
- Implement converter Int, UInt, DInt, Real, BCD, String.
- Test voi PLC 192.168.250.1.

### Phase 3 - Realtime Tag Engine

- Tao tag config.
- Polling theo group.
- Cache realtime.
- Binding UI.
- Quality Good/Stale/Disconnected.

### Phase 4 - PostgreSQL

- Tao migration/schema.
- Luu users, tags, events, alarms, weighing snapshots.
- Tao repository/service.

### Phase 5 - Alarm/Event

- Alarm bit ON la loi.
- Alarm analog HiHi.
- Popup alarm.
- Event history.

### Phase 6 - Weighing and report

- Cau hinh 3 ca/ngay.
- Snapshot 2 can.
- Export Excel template thang.
- In truc tiep.

### Phase 7 - RS485

- Host Link driver.
- Modbus RTU driver sau khi xac nhan mapping.
- Man hinh chon giao thuc.

### Phase 8 - 24/7 hardening

- Reconnect PLC.
- Buffer khi mat DB.
- Backup PostgreSQL.
- Archive du lieu cu.
- Canh bao dung luong o cung.
- Test chay dai han.

## 7. Checklist task cho AI/dev

1. Tao solution va project structure.
2. Tao WPF MVVM shell.
3. Tao `IPlcDriver`.
4. Tao `PlcAddress`, `PlcDataType`, `MemoryArea`.
5. Tao `TagDefinition`, `TagQuality`.
6. Implement FINS/TCP connect.
7. Implement FINS/TCP read word.
8. Implement FINS/TCP write word.
9. Implement FINS/TCP read/write bit.
10. Implement data converters.
11. Tao tag config import/export.
12. Tao realtime polling service.
13. Tao connection monitor.
14. Tao PostgreSQL schema.
15. Tao event logger.
16. Tao alarm engine.
17. Tao weighing snapshot service.
18. Tao Excel report service.
19. Tao login/Admin/Operator.
20. Tao main overview UI.
21. Tao alarm UI.
22. Tao event UI.
23. Tao weighing UI.
24. Tao report UI.
25. Tao settings UI cho PLC/serial/database/shift.
26. Tao backup service.
27. Test mat PLC.
28. Test mat DB.
29. Test write khi disconnected.
30. Test chay 24h.
31. Dong goi installer.
32. Viet tai lieu van hanh.

## 8. Tieu chi nghiem thu MVP

- App WPF mo duoc tren Windows 11 Pro.
- FINS/TCP connect duoc PLC IP 192.168.250.1.
- Doc/ghi duoc CIO, W, H, D theo bit/word.
- Doc dung REAL IEEE754 32-bit word order binh thuong.
- UI khong bi treo khi mat PLC.
- Mat PLC thi reconnect, khoa write, tag thanh Stale.
- PostgreSQL luu duoc event, alarm, weighing snapshot.
- Mat DB thi app van dieu khien duoc, co buffer tam.
- Bao cao Excel ghi dung ca 1/2/3, ngay, thang, nam.
- Chay test lien tuc toi thieu 24h cho MVP.

## 9. Cau hoi con lai truoc khi lap trinh sau hon

1. Chu ky polling mong muon cho tag realtime la bao nhieu?
2. File Excel template thang co san chua?
3. Dia chi tag thuc te cua 2 can bang tai nam o D nao?
4. Dia chi lenh Start/Stop/Reset cua tung bang tai nam o W/H nao?
5. PostgreSQL se cai tren cung PC HMI hay may khac?
