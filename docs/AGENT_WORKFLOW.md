# Multi-Agent Workflow for SCADA-CJ2M

## 1. Muc dich

Tai lieu nay dinh nghia cach chia viec cho cac agent khi phat trien he thong SCADA-CJ2M. Moi agent phai bam theo `docs/SCADA_CJ2M_PLAN_V1.md`.

Muc tieu cua workflow:

- Chia nho cong viec theo module doc lap.
- Co agent kiem tra viec thuc hien co bam plan hay khong.
- Co agent danh gia chat luong va de xuat cai tien.
- Moi de xuat cai tien phai duoc trinh bay va thao luan voi chu du an truoc khi tien hanh.

## 2. Nguyen tac bat buoc

1. Plan goc la `docs/SCADA_CJ2M_PLAN_V1.md`.
2. Agent thuc hien khong duoc tu y doi kien truc da chot.
3. Agent thuc hien khong duoc tu y them framework/package lon neu chua co ly do va chua duoc chap thuan.
4. Agent danh gia bam plan chi kiem tra sai lech so voi plan, khong sua code truc tiep neu khong duoc giao.
5. Agent chat luong va cai tien chi duoc de xuat cai tien, khong tu y implement.
6. Neu cai tien anh huong scope, kien truc, database schema, giao thuc PLC, UI workflow, backup, bao cao, hoac an toan van hanh thi phai hoi chu du an truoc.
7. Moi task hoan thanh phai co output ro rang: file da sua, tinh nang da lam, cach test, rui ro con lai.

## 3. Vai tro agent

### 3.1 Main Coordinator Agent

Vai tro: dieu phoi chung, nhan yeu cau tu chu du an, chia task, tong hop ket qua, dua ra quyet dinh cuoi cung sau khi co review.

Trach nhiem:

- Giu plan tong the.
- Chia task cho Implementation Agents.
- Yeu cau Plan Compliance Reviewer danh gia task.
- Yeu cau Quality Improvement Reviewer danh gia chat luong va de xuat cai tien.
- Trinh bay de xuat cai tien cho chu du an truoc khi implement.
- Khong de cac agent sua trung mot file/module trong cung mot vong neu co nguy co conflict.

### 3.2 Implementation Agents

Vai tro: thuc hien code/document theo module.

Danh sach de xuat:

- Agent A01 - PLC FINS/TCP Driver
- Agent A02 - PLC Data Converter and Addressing
- Agent A03 - Realtime Tag Engine
- Agent A04 - WPF MVVM Shell and UI Pages
- Agent A05 - PostgreSQL Infrastructure
- Agent A06 - Alarm and Event Engine
- Agent A07 - Weighing Snapshot and Report Excel
- Agent A08 - Auth and Permission
- Agent A09 - RS485 Host Link and Modbus RTU
- Agent A10 - Backup, Archive, 24/7 Hardening

Moi implementation agent phai doc:

- `docs/SCADA_CJ2M_PLAN_V1.md`
- File prompt rieng trong `docs/agents/`
- Code lien quan den module duoc giao

### 3.3 Plan Compliance Reviewer

Vai tro: danh gia ket qua co bam plan hay khong.

Reviewer nay tra loi cac cau hoi:

- Task co dung phase va module trong plan khong?
- Co them scope ngoai plan khong?
- Co vi pham nguyen tac UI khong doc PLC truc tiep khong?
- Co vi pham interface `IPlcDriver` khong?
- Co lam lech uu tien MVP FINS/TCP truoc khong?
- Co bo sot acceptance criteria nao khong?

Ket qua review phai co:

- Pass/Fail.
- Cac diem lech plan.
- File/line lien quan neu co.
- De xuat sua de quay lai dung plan.

### 3.4 Quality Improvement Reviewer

Vai tro: danh gia chat luong code, do on dinh, kha nang mo rong va de xuat cai tien.

Reviewer nay khong duoc tu y implement. Output chi la de xuat.

Moi de xuat phai gom:

- Van de hien tai.
- Rui ro neu khong sua.
- Phuong an cai tien.
- Anh huong den scope/thoi gian.
- File/module bi anh huong.
- Muc do uu tien: P0/P1/P2/P3.
- Can chu du an phe duyet hay khong.

## 4. Luong lam viec theo vong

Moi vong phat trien nen di theo thu tu:

1. Coordinator chon task tu roadmap.
2. Implementation Agent thuc hien task trong pham vi hep.
3. Implementation Agent bao cao file da sua va cach test.
4. Plan Compliance Reviewer kiem tra bam plan.
5. Quality Improvement Reviewer danh gia chat luong va de xuat cai tien.
6. Coordinator tong hop ket qua.
7. Neu co de xuat cai tien, Coordinator trinh bay cho chu du an.
8. Chi implement cai tien sau khi chu du an dong y.

## 5. Ma hoa trang thai task

- `TODO`: chua lam.
- `IN_PROGRESS`: dang lam.
- `IMPLEMENTED`: da code xong, chua review.
- `PLAN_REVIEWED`: da review bam plan.
- `QUALITY_REVIEWED`: da review chat luong.
- `APPROVED`: chu du an dong y.
- `REWORK`: can sua lai.
- `DONE`: da xong va da verify.

## 6. Quy tac phe duyet cai tien

Cac thay doi sau bat buoc phai trinh bay truoc:

- Doi kien truc solution/project.
- Doi interface public, dac biet `IPlcDriver`.
- Them package ben ngoai.
- Doi database schema lon.
- Doi flow van hanh UI.
- Doi logic doc/ghi PLC.
- Doi co che backup/archive.
- Doi format bao cao Excel.
- Them chuc nang ngoai MVP.

Mau trinh bay cai tien:

```text
De xuat cai tien:
- Van de:
- Rui ro:
- Phuong an:
- Anh huong:
- File/module:
- Uu tien:
- Can phe duyet: Co/Khong
```

## 7. Thu tu agent nen dung theo phase

### Phase 1 - Foundation

- A04 WPF MVVM Shell and UI Pages
- Plan Compliance Reviewer
- Quality Improvement Reviewer

### Phase 2 - FINS/TCP

- A01 PLC FINS/TCP Driver
- A02 PLC Data Converter and Addressing
- Plan Compliance Reviewer
- Quality Improvement Reviewer

### Phase 3 - Realtime Tag Engine

- A03 Realtime Tag Engine
- A02 PLC Data Converter and Addressing
- Plan Compliance Reviewer
- Quality Improvement Reviewer

### Phase 4 - PostgreSQL

- A05 PostgreSQL Infrastructure
- Plan Compliance Reviewer
- Quality Improvement Reviewer

### Phase 5 - Alarm/Event

- A06 Alarm and Event Engine
- Plan Compliance Reviewer
- Quality Improvement Reviewer

### Phase 6 - Weighing/Report

- A07 Weighing Snapshot and Report Excel
- Plan Compliance Reviewer
- Quality Improvement Reviewer

### Phase 7 - Auth

- A08 Auth and Permission
- Plan Compliance Reviewer
- Quality Improvement Reviewer

### Phase 8 - RS485

- A09 RS485 Host Link and Modbus RTU
- Plan Compliance Reviewer
- Quality Improvement Reviewer

### Phase 9 - Hardening

- A10 Backup, Archive, 24/7 Hardening
- Plan Compliance Reviewer
- Quality Improvement Reviewer

