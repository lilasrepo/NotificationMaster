# NotificationMaster（繁中服移植版）

遊戲縮到最小或在背景時，發生指定的事件就通知你。

這是 [NightmareXIV/NotificationMaster](https://github.com/NightmareXIV/NotificationMaster) 的非官方移植版，供繁體中文版 FFXIV 使用。所有插件的安裝方式和說明請看[插件總覽](https://github.com/lilasrepo/DalamudPlugins#readme)。

## 功能

- 副本配對成功、過場動畫結束、登入錯誤
- 採集力恢復、有魚咬鉤
- 聊天訊息、接近地圖標記、怪物被拉走
- 可以用工作列閃爍、系統通知或音效提醒

## 安裝

1. 在遊戲內輸入 `/xlsettings`，切到「實驗性功能」分頁。
2. 在「自訂插件存放庫」貼上下面的網址，按 **+**，再儲存。

   ```
   https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/main/pluginmaster.json
   ```

3. 輸入 `/xlplugins`，搜尋 **NotificationMaster** 並安裝。

## 使用方式

輸入 `/pnotify` 開啟設定，勾選要通知的事件。

| 指令 | 說明 |
|---|---|
| `/pnotify` | 開關設定視窗 |
| `/pnotify s <分鐘>` | 暫停通知一段時間 |
| `/pnotify r` | 恢復通知 |
| `/gp <數字>` | 採集力到達這個數字時通知 |

## 問題回報

請到 [DalamudPlugins 的 Issues](https://github.com/lilasrepo/DalamudPlugins/issues) 回報，**不要回報給原作者**。

## 原作者與授權

- 原作者：NightmareXIV
- 原始 repo：[NightmareXIV/NotificationMaster](https://github.com/NightmareXIV/NotificationMaster)
- 授權依原始 repo 為準，著作權屬於原作者。
- 使用第三方插件可能違反遊戲規範，請自行評估並承擔風險。

---

**English**: Unofficial port of [NightmareXIV/NotificationMaster](https://github.com/NightmareXIV/NotificationMaster) for the Traditional Chinese FFXIV client. All original work belongs to its authors. Please report problems with this port [here](https://github.com/lilasrepo/DalamudPlugins/issues), not to the original authors.
