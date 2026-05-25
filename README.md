# 撲克牌麻將 Poker Mahjong

## 專案簡介

本專案以原本的五張撲克牌 Windows Forms 專案為模板，改造成「撲克牌麻將」遊戲。遊戲使用 52 張撲克牌圖片，搭配 Windows 系統音效，讓玩家透過「摸牌、出牌、檢查胡牌」完成一局簡化版麻將玩法。

## 遊戲規則

玩家一開始會拿到 13 張手牌，每回合按下「摸牌」後變成 14 張，接著可以檢查是否胡牌，或選擇一張牌打出。

胡牌條件：14 張牌必須能組成：

- 4 組面子
- 1 組對子

面子有兩種：

1. **刻子**：三張相同點數，例如 7♣、7♦、7♥。
2. **順子**：同花色連續三張，例如 5♠、6♠、7♠。

特殊牌型：

- **七對**：7 組相同點數的對子。

## 操作方式

1. 選擇難度：新手、一般、高手。
2. 選擇底分：100、300、500、1000。
3. 按下「開始新局」。
4. 按下「摸牌」。
5. 若覺得已經胡牌，按下「檢查胡牌」。
6. 若沒有胡牌，點選一張牌，再按「出牌」。
7. 在最大輪數內胡牌即獲勝，否則流局。

## 功能特色

- 動態產生 14 張 PictureBox 作為手牌區。
- 使用原本撲克牌圖片資源顯示牌面。
- 可選擇難度與底分。
- 具備摸牌、選牌、出牌、胡牌判斷流程。
- 內建胡牌演算法，可判斷「4 面子 + 1 對子」與「七對」。
- 使用 System.Media.SystemSounds 播放摸牌、出牌、胡牌、失敗等音效。

## 執行方式

1. 使用 Visual Studio 開啟 `Poker.sln`。
2. 確認啟動專案為 `Poker`。
3. 按下 `F5` 或點選「開始偵錯」。
4. 進入遊戲畫面後，按「開始新局」即可遊玩。

## 專案結構

```text
Poker/
├── frmPoker.cs              # 主要遊戲邏輯：發牌、摸牌、出牌、胡牌判斷
├── frmPoker.Designer.cs     # Windows Forms 介面元件
├── Program.cs               # 程式進入點
├── Resources/               # 撲克牌圖片資源
└── Properties/Resources.resx # 圖片資源設定
```

## 截圖

請執行遊戲後截圖，放到：

```text
screenshots/game_screen.png
```

README 可使用以下格式放入截圖：

```markdown
![遊戲畫面](screenshots/game_screen.png)
```

## 開發心得

本次作業從原本的五張撲克牌遊戲延伸成撲克牌麻將，最大的挑戰是胡牌判斷。因為撲克牌沒有麻將的牌種分類，所以我將規則簡化成「同點數三張」與「同花色連號三張」。程式上使用遞迴方式嘗試拆解手牌，判斷是否能形成 4 組面子與 1 組對子。

透過這次實作，我練習到 Windows Forms 的動態元件產生、PictureBox 圖片顯示、按鈕事件處理、List 資料結構、遞迴判斷邏輯，以及音效播放。也更了解如何把既有專案改造成新的遊戲規則。

## GitHub Commit 建議

```text
git add .
git commit -m "Create poker mahjong game layout"
git commit -m "Implement draw discard and win checking logic"
git commit -m "Add README and gameplay instructions"
```

