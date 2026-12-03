# Unity 2D 倖存者：敵人難度成長系統

適用基準：Leiya-Jhang/2DHOME 的 Develop 分支，2026-12-03 查閱。數值公式參考 Leiya-Jhang/3DHW 的 develop 分支 EnemyGrowthModule.cs、PlayerExperience.cs。Unity 6。

## 安裝

先備份專案或建立 Git 提交。將 Scripts 內的 7 個 .cs 檔放入既有 Assets/Scripts，新增同名檔案不存在的兩個腳本，並替換其餘五個腳本；不要刪除原有 .meta。若本機已有 PlayerExperience，請比對而不是建立同名類別。

| 檔案 | 動作 |
|---|---|
| PlayerExperience.cs | 新增，管理等級與經驗值 |
| EnemyGrowthModule.cs | 新增，根據玩家等級計算敵人成長量 |
| PlayerUnit.cs | 替換，提供 Level 與 AddExperience，保留血量事件 |
| DeadModule.cs | 替換，真正的敵人死亡事件才發放 1 EXP |
| EnemyMovement.cs | 替換，公開 MoveSpeed 與 SetMoveSpeed，保留 2D 移動 |
| EnemyAttackModule.cs | 替換，公開 ContactDamage 與 SetContactDamage，保留 2D 碰撞 |
| EnemyPool.cs | 替換，啟用後套用成長並恢復滿血 |

原本的 EnemyStatus、EnemyUnit、EnemySpawner、PooledEnemy、HealthBarView、EnemyHealthPresenter、PlayerHealthPresenter、GameManager 均不替換。

## 第一節（50 分鐘）：等級來源與成長規則

1. 加入 PlayerExperience.cs，修改 PlayerUnit.cs 與 DeadModule.cs。
2. 在玩家 GameObject 掛上 PlayerExperience，確認 First Level Requirement = 5。GameManager 的 Player 必須指向現有 PlayerUnit。
3. 確認敵人 Prefab 原本已掛 DeadModule。進入 Play Mode，擊殺 5 隻敵人，Console 顯示升至 Lv.2；單純回收不會獲得 EXP。
4. 升級門檻每次增加 10%，小數向上取整：5、6、7、8、9……。可在 PlayerExperience 元件的右上選單按「課堂測試：提升一級」快速測試；正式遊戲只依實際經驗值升級。

## 第二節（50 分鐘）：敵人成長與數值接口

1. 替換 EnemyMovement.cs、EnemyAttackModule.cs，新增 EnemyGrowthModule.cs。
2. 開啟 Enemy Prefab，掛上 EnemyGrowthModule，預設 Health Delta = 5、Damage Delta = 1、Move Speed Delta = 0.2。
3. 確認同一個 GameObject 上已有 EnemyUnit、EnemyStatus、EnemyMovement、EnemyAttackModule、Rigidbody2D、Collider2D；不新增另一個移動或碰撞腳本。
4. 公式：upgrades = level - 1；cycles = upgrades / 3；remainder = upgrades % 3。三項強化次數分別為 cycles + (remainder >= 1 ? 1 : 0)、cycles + (remainder >= 2 ? 1 : 0)、cycles。
5. 每次計算都由 Awake 保存的基礎值開始，不能把目前屬性當作新的基礎值。既有敵人於 Update 察覺等級變化時同步強化，最大生命增加不立即回血，符合 3D 版本原始規則。

## 第三節（50 分鐘）：物件池與驗收

1. 替換 EnemyPool.cs，注意移除原先在 SetActive(true) 之前的 RestoreFullHealth 呼叫。
2. Spawn 中先設定位置及速度，再加入 active，啟用物件，呼叫 ApplyForSpawn，最後 RestoreFullHealth。這樣初次生成的 Awake 已執行，而且滿血以新的最大生命為準。
3. 確認 EnemyPool 的 Enemy Prefab 指向已更新的 Prefab 並儲存。既有 EnemySpawner 不變。
4. 在 Play Mode 用 PlayerExperience 的元件選單升級，在 EnemyPool 的元件選單測試生成敵人。可暫時將 Initial Size、Maximum Size 設為 1 並關閉 EnemySpawner，方便反覆使用同一個敵人測試；測試後恢復原值。

## 預期結果

以下假設 Prefab 基礎最大生命 30、碰撞傷害 10、移速 3；以實際 Inspector 基礎值為準。

| 玩家等級 | 敵人最大生命 | 碰撞傷害 | 移速 |
|---:|---:|---:|---:|
| 1 | 30 | 10 | 3.0 |
| 2 | 35 | 10 | 3.0 |
| 3 | 35 | 11 | 3.0 |
| 4 | 35 | 11 | 3.2 |
| 5 | 40 | 11 | 3.2 |
| 6 | 40 | 12 | 3.2 |
| 7 | 40 | 12 | 3.4 |

- 擊殺一次僅增加一次經驗值；回收而非死亡不增加經驗值。
- Lv.2 已存在敵人的最大生命增加 5，當前生命不增加，頭頂血條依新比例刷新。
- Lv.2 新生成敵人滿血，且同一個敵人再次生成後仍為相同最大生命，不會重複加成。
- Lv.3 測試碰撞傷害，Lv.4 測試移動速度，Lv.5 確認循環。
- 確認玩家、敵人血條、物件池回收、追蹤、2D 碰撞攻擊正常。

## 交付限制

程式碼依 GitHub 讀取的腳本靜態改寫，沒有在 Unity Editor 編譯或 Play Mode 驗收；未修改 GitHub、Unity Prefab 或場景。原 2D 遠端未包含 PlayerExperience，故補上 3D 版經驗值程式與死亡接線。課堂測試選單是本教材新增的輔助功能。與原 3D 成長公式相同，但生成時的套用順序特別配合 2D 物件池及 HealthChanged 事件。
