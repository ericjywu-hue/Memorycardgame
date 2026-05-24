# 🃏 記憶翻牌遊戲 (Memory Card Game)

視窗程式設計 (II) 作業二 — 棋牌類遊戲

---

## 📋 專案簡介

這是一款使用 **C# Windows Forms (.NET Framework 4.7.2)** 開發的記憶翻牌遊戲。  
玩家在 **60 秒**內翻開卡牌，找出所有相同圖案的配對，挑戰最高分數！

- 4×4 共 16 張卡牌，包含 8 對不同圖案
- 計分制度：配對成功 +10 分，配對失敗 -2 分
- 全程語音音效回饋（使用 TTSMAKER 產生）

---

## 🎮 遊戲規則

1. 遊戲開始，16 張卡牌背面朝上，隨機排列
2. 每次點擊翻開一張牌，接著再點第二張
3. ✅ **兩張牌相同** → 配對成功，得 **+10 分**，牌保持翻開（綠色）
4. ❌ **兩張牌不同** → 配對失敗，扣 **2 分**，牌在 0.7 秒後自動翻回
5. 在 **60 秒**內配對所有 8 對即獲勝
6. 時間歸零前未完成則遊戲結束，顯示最終得分

---

## 🖼️ 遊戲畫面截圖

<img width="655" height="838" alt="image" src="https://github.com/user-attachments/assets/03503993-12dc-4af7-aedc-4716c9444939" />

---

## 🔊 音效說明

音效由 [TTSMAKER](https://ttsmaker.com/zh-hk) 產生，放置於 `Sounds\` 資料夾：

| 檔名 | 播放時機 | 語音內容 |
|------|----------|----------|
| `flip.wav`  | 每次翻牌時 | 「翻牌」 |
| `match.wav` | 配對成功時 | 「太棒了！答對了！」 |
| `fail.wav`  | 配對失敗時 | 「哎呀，記錯囉！」 |
| `win.wav`   | 遊戲勝利時 | 「恭喜通關！」 |

> 若音效檔不存在，遊戲仍可正常執行，只是沒有聲音。

---

## 🚀 如何執行

### 環境需求

- Windows 10 / 11
- Visual Studio 2022
- .NET Framework 4.7.2

### 執行步驟

```bash
git clone https://github.com/<你的帳號>/Memorycardgame.git
```

1. 用 Visual Studio 開啟 `Memorycardgame.sln`
2. 按 **F5** 執行（或 `Ctrl+F5` 不附加偵錯）

---

## 📁 專案結構

```
Memorycardgame/
├── Memorycardgame.sln
├── .gitignore
├── README.md
└── Memorycardgame/
    ├── Program.cs              # 程式進入點
    ├── frmMemorycard.cs        # 遊戲主邏輯
    ├── frmMemorycard.Designer.cs
    └── Sounds/                 # 語音音效檔
        ├── flip.wav
        ├── match.wav
        ├── fail.wav
        └── win.wav
```

---

## ⚙️ 技術說明

| 項目 | 說明 |
|------|------|
| 語言 | C# |
| 框架 | Windows Forms (.NET Framework 4.7.2) |
| 洗牌演算法 | Fisher-Yates Shuffle |
| 翻牌延遲 | `System.Windows.Forms.Timer`（700ms） |
| 音效播放 | `System.Media.SoundPlayer` |
| 倒數計時 | `System.Windows.Forms.Timer`（每 1000ms） |

---

## 📚 資料來源

- 洗牌演算法：[Fisher-Yates Shuffle - Wikipedia](https://en.wikipedia.org/wiki/Fisher%E2%80%93Yates_shuffle)
- 音效製作：[TTSMAKER 免費文字轉語音](https://ttsmaker.com/zh-hk)
- Windows Forms 文件：[Microsoft Learn](https://learn.microsoft.com/zh-tw/dotnet/desktop/winforms/)
