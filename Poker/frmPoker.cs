using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Poker
{
    public partial class frmPoker : Form
    {
        // 撲克牌麻將：使用 52 張撲克牌，目標是組成 4 組面子 + 1 組對子。
        // 面子規則：
        // 1. 刻子：三張相同點數，例如 7♠ 7♥ 7♦。
        // 2. 順子：同花色連續三張，例如 5♣ 6♣ 7♣。
        // 對子規則：兩張相同點數。

        private PictureBox[] pic = new PictureBox[14];
        private List<int> deck = new List<int>();
        private List<int> hand = new List<int>();
        private List<int> discardPile = new List<int>();

        private readonly Random rand = new Random();
        private int deckIndex = 0;
        private int selectedIndex = -1;
        private int round = 0;
        private int maxRound = 18;
        private int score = 0;
        private int basePoint = 100;
        private bool hasDrawn = false;
        private bool gameOver = true;

        public frmPoker()
        {
            InitializeComponent();
            BuildPokerMahjongUI();
            InitializeGameOptions();
            BindEvents();
        }

        private void BuildPokerMahjongUI()
        {
            this.Text = "撲克牌麻將";
            this.ClientSize = new Size(960, 620);
            this.BackColor = Color.FromArgb(33, 92, 68);

            grpPoker.Text = "我的手牌（13 張，摸牌後 14 張）";
            grpPoker.Font = new Font("微軟正黑體", 12F, FontStyle.Bold);
            grpPoker.ForeColor = Color.White;
            grpPoker.BackColor = Color.FromArgb(20, 74, 52);
            grpPoker.Location = new Point(16, 15);
            grpPoker.Size = new Size(928, 300);
            grpPoker.Controls.Clear();

            for (int i = 0; i < pic.Length; i++)
            {
                pic[i] = new PictureBox();
                pic[i].Name = "picMahjong" + i;
                pic[i].Image = GetImage("back");
                pic[i].SizeMode = PictureBoxSizeMode.StretchImage;
                pic[i].Width = 82;
                pic[i].Height = 118;
                pic[i].Left = 18 + (i % 7) * 127;
                pic[i].Top = 32 + (i / 7) * 138;
                pic[i].Visible = false;
                pic[i].Enabled = false;
                pic[i].BorderStyle = BorderStyle.None;
                pic[i].Click += Pic_Click;
                grpPoker.Controls.Add(pic[i]);
            }

            groupBox1.Text = "遊戲設定";
            groupBox1.Font = new Font("微軟正黑體", 11F, FontStyle.Regular);
            groupBox1.BackColor = Color.FromArgb(230, 245, 235);
            groupBox1.Location = new Point(16, 325);
            groupBox1.Size = new Size(928, 82);

            label1.Text = "難度";
            label1.Location = new Point(24, 36);
            cmbRole.Location = new Point(80, 31);
            cmbRole.Size = new Size(180, 28);

            label2.Text = "底分";
            label2.Location = new Point(310, 36);
            cmbBet.Location = new Point(365, 31);
            cmbBet.Size = new Size(150, 28);

            btnBet.Text = "開始新局";
            btnBet.Location = new Point(555, 25);
            btnBet.Size = new Size(120, 40);
            btnBet.BackColor = Color.FromArgb(255, 234, 167);

            grpButton.Text = "操作區";
            grpButton.Font = new Font("微軟正黑體", 11F, FontStyle.Regular);
            grpButton.BackColor = Color.FromArgb(230, 245, 235);
            grpButton.Location = new Point(16, 420);
            grpButton.Size = new Size(928, 165);

            btnDealCard.Text = "摸牌";
            btnDealCard.Location = new Point(18, 38);
            btnDealCard.Size = new Size(105, 45);

            btnChangeCard.Text = "出牌";
            btnChangeCard.Location = new Point(138, 38);
            btnChangeCard.Size = new Size(105, 45);

            btnCheck.Text = "檢查胡牌";
            btnCheck.Location = new Point(258, 38);
            btnCheck.Size = new Size(125, 45);

            lblResult.Location = new Point(405, 25);
            lblResult.Size = new Size(505, 120);
            lblResult.Font = new Font("微軟正黑體", 10F, FontStyle.Regular);
            lblResult.TextAlign = ContentAlignment.MiddleLeft;
            lblResult.BackColor = Color.White;
            lblResult.Text = "玩法：按「開始新局」後，先摸牌，再選一張牌出掉。\n目標：14 張牌能組成 4 組面子 + 1 組對子。";
        }

        private void InitializeGameOptions()
        {
            cmbRole.Items.Clear();
            cmbRole.Items.Add("新手：20 輪");
            cmbRole.Items.Add("一般：18 輪");
            cmbRole.Items.Add("高手：14 輪");
            cmbRole.SelectedIndex = 1;

            cmbBet.Items.Clear();
            cmbBet.Items.Add("100");
            cmbBet.Items.Add("300");
            cmbBet.Items.Add("500");
            cmbBet.Items.Add("1000");
            cmbBet.Text = "100";

            btnDealCard.Enabled = false;
            btnChangeCard.Enabled = false;
            btnCheck.Enabled = false;
        }

        private void BindEvents()
        {
            btnBet.Click -= btnBet_Click;
            btnBet.Click += btnBet_Click;

            btnDealCard.Click -= btnDealCard_Click;
            btnDealCard.Click += btnDealCard_Click;

            btnChangeCard.Click -= btnChangeCard_Click;
            btnChangeCard.Click += btnChangeCard_Click;

            btnCheck.Click -= btnCheck_Click;
            btnCheck.Click += btnCheck_Click;
        }

        private void btnBet_Click(object sender, EventArgs e)
        {
            int value;
            if (!int.TryParse(cmbBet.Text, out value) || value <= 0)
            {
                MessageBox.Show("請輸入正確的底分，例如 100、300、500。", "底分錯誤");
                return;
            }

            basePoint = value;

            if (cmbRole.SelectedIndex == 0) maxRound = 20;
            else if (cmbRole.SelectedIndex == 1) maxRound = 18;
            else maxRound = 14;

            NewRound();
        }

        private void NewRound()
        {
            deck.Clear();
            hand.Clear();
            discardPile.Clear();

            for (int i = 0; i < 52; i++) deck.Add(i);
            ShuffleDeck();

            deckIndex = 0;
            round = 0;
            score = 0;
            selectedIndex = -1;
            hasDrawn = false;
            gameOver = false;

            for (int i = 0; i < 13; i++) hand.Add(DrawFromDeck());
            SortHand();
            ShowCards();

            btnDealCard.Enabled = true;
            btnChangeCard.Enabled = false;
            btnCheck.Enabled = false;
            cmbRole.Enabled = false;
            cmbBet.Enabled = false;

            SystemSounds.Asterisk.Play();
            UpdateMessage("新局開始！請按「摸牌」。\n" + GetRuleText());
        }

        private async void btnDealCard_Click(object sender, EventArgs e)
        {
            if (gameOver) return;
            if (hasDrawn)
            {
                UpdateMessage("你已經摸過牌，請先選一張牌並按「出牌」。");
                return;
            }

            if (deckIndex >= deck.Count)
            {
                FinishGame(false, "牌堆用完，流局。 ");
                return;
            }

            UpdateMessage("摸牌中...");
            await Task.Delay(250);

            hand.Add(DrawFromDeck());
            SortHand();
            hasDrawn = true;
            selectedIndex = -1;
            ShowCards();

            btnDealCard.Enabled = false;
            btnChangeCard.Enabled = false;
            btnCheck.Enabled = true;

            SystemSounds.Asterisk.Play();
            UpdateMessage("已摸牌，目前 14 張。可以先按「檢查胡牌」，或點選一張牌後按「出牌」。");
        }

        private void Pic_Click(object sender, EventArgs e)
        {
            if (gameOver || !hasDrawn) return;

            PictureBox clickedPic = sender as PictureBox;
            int index = Array.IndexOf(pic, clickedPic);
            if (index < 0 || index >= hand.Count) return;

            selectedIndex = index;
            ShowCards();
            pic[index].BorderStyle = BorderStyle.Fixed3D;
            pic[index].Top -= 12;

            btnChangeCard.Enabled = true;
            UpdateMessage("已選擇第 " + (index + 1) + " 張牌：「" + CardName(hand[index]) + "」，按「出牌」丟棄。 ");
        }

        private void btnChangeCard_Click(object sender, EventArgs e)
        {
            if (gameOver || !hasDrawn) return;
            if (selectedIndex < 0 || selectedIndex >= hand.Count)
            {
                UpdateMessage("請先點選一張想丟掉的牌。 ");
                return;
            }

            int discarded = hand[selectedIndex];
            hand.RemoveAt(selectedIndex);
            discardPile.Add(discarded);
            selectedIndex = -1;
            hasDrawn = false;
            round++;

            SortHand();
            ShowCards();

            btnDealCard.Enabled = true;
            btnChangeCard.Enabled = false;
            btnCheck.Enabled = false;

            SystemSounds.Beep.Play();

            if (round >= maxRound)
            {
                FinishGame(false, "已達最大輪數，未胡牌。 ");
                return;
            }

            UpdateMessage("你打出了「" + CardName(discarded) + "」。第 " + round + " / " + maxRound + " 輪，請繼續摸牌。\n" + GetDiscardText());
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (gameOver) return;

            if (hand.Count != 14)
            {
                UpdateMessage("胡牌檢查需要 14 張牌，請先摸牌。 ");
                return;
            }

            string handType;
            int multiplier;
            bool win = CheckWin(out handType, out multiplier);

            if (win)
            {
                int add = basePoint * multiplier;
                score += add;
                FinishGame(true, "恭喜胡牌！牌型：" + handType + "，倍率：" + multiplier + "，得分：+" + add + "。 ");
            }
            else
            {
                SystemSounds.Hand.Play();
                UpdateMessage("尚未胡牌。請點選一張牌出掉，再繼續摸牌。\n提示：試著留下同點數、同花色連號的牌。 ");
            }
        }

        private void FinishGame(bool win, string message)
        {
            gameOver = true;
            btnDealCard.Enabled = false;
            btnChangeCard.Enabled = false;
            btnCheck.Enabled = false;
            cmbRole.Enabled = true;
            cmbBet.Enabled = true;
            btnBet.Enabled = true;

            if (win) SystemSounds.Exclamation.Play();
            else SystemSounds.Hand.Play();

            UpdateMessage(message + "\n按「開始新局」可以重新挑戰。\n" + GetStatusText());
        }

        private void ShuffleDeck()
        {
            for (int i = 0; i < deck.Count; i++)
            {
                int r = rand.Next(i, deck.Count);
                int temp = deck[i];
                deck[i] = deck[r];
                deck[r] = temp;
            }
        }

        private int DrawFromDeck()
        {
            int card = deck[deckIndex];
            deckIndex++;
            return card;
        }

        private void SortHand()
        {
            hand = hand.OrderBy(c => c / 4).ThenBy(c => c % 4).ToList();
        }

        private void ShowCards()
        {
            for (int i = 0; i < pic.Length; i++)
            {
                pic[i].Visible = i < hand.Count;
                pic[i].Enabled = i < hand.Count;
                pic[i].BorderStyle = BorderStyle.None;
                pic[i].Top = 32 + (i / 7) * 138;

                if (i < hand.Count)
                {
                    pic[i].Image = GetImage(hand[i] + 1);
                    pic[i].Tag = hand[i];
                }
                else
                {
                    pic[i].Image = GetImage("back");
                    pic[i].Tag = null;
                }
            }
        }

        private void UpdateMessage(string message)
        {
            lblResult.Text = message + "\n\n" + GetStatusText();
        }

        private string GetStatusText()
        {
            return "剩餘牌數：" + (deck.Count - deckIndex) +
                   "　輪數：" + round + " / " + maxRound +
                   "　底分：" + basePoint +
                   "　分數：" + score;
        }

        private string GetRuleText()
        {
            return "胡牌條件：14 張牌 = 4 組面子 + 1 組對子。面子可以是同點數三張，或同花色連續三張。";
        }

        private string GetDiscardText()
        {
            if (discardPile.Count == 0) return "棄牌區：無";

            int start = Math.Max(0, discardPile.Count - 5);
            List<string> names = new List<string>();
            for (int i = start; i < discardPile.Count; i++) names.Add(CardName(discardPile[i]));
            return "最近棄牌：" + string.Join("、", names.ToArray());
        }

        private string CardName(int card)
        {
            string[] ranks = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
            string[] suits = { "♣", "♦", "♥", "♠" };
            return suits[card % 4] + ranks[card / 4];
        }

        private Image GetImage(string name)
        {
            return Properties.Resources.ResourceManager.GetObject(name) as Image;
        }

        private Image GetImage(int num)
        {
            return GetImage("pic" + num);
        }

        private bool CheckWin(out string handType, out int multiplier)
        {
            if (IsSevenPairs())
            {
                handType = "七對";
                multiplier = 8;
                return true;
            }

            if (IsStandardWin())
            {
                handType = "一般胡牌（4 面子 + 1 對子）";
                multiplier = 5;
                return true;
            }

            handType = "未胡牌";
            multiplier = 0;
            return false;
        }

        private bool IsSevenPairs()
        {
            int[] rankCount = CountRanks(hand);
            int pairCount = 0;

            for (int i = 0; i < rankCount.Length; i++)
            {
                if (rankCount[i] == 2) pairCount++;
                else if (rankCount[i] != 0) return false;
            }

            return pairCount == 7;
        }

        private bool IsStandardWin()
        {
            int[] rankCount = CountRanks(hand);

            for (int rank = 0; rank < 13; rank++)
            {
                if (rankCount[rank] >= 2)
                {
                    int[,] counts = BuildCountTable(hand);
                    int removed = 0;

                    for (int suit = 0; suit < 4 && removed < 2; suit++)
                    {
                        if (counts[rank, suit] > 0)
                        {
                            counts[rank, suit]--;
                            removed++;
                        }
                    }

                    if (removed == 2 && CanFormMelds(counts)) return true;
                }
            }

            return false;
        }

        private int[] CountRanks(List<int> cards)
        {
            int[] rankCount = new int[13];
            foreach (int card in cards) rankCount[card / 4]++;
            return rankCount;
        }

        private int[,] BuildCountTable(List<int> cards)
        {
            int[,] counts = new int[13, 4];
            foreach (int card in cards) counts[card / 4, card % 4]++;
            return counts;
        }

        private bool CanFormMelds(int[,] counts)
        {
            int firstRank = -1;
            int firstSuit = -1;

            for (int r = 0; r < 13; r++)
            {
                for (int s = 0; s < 4; s++)
                {
                    if (counts[r, s] > 0)
                    {
                        firstRank = r;
                        firstSuit = s;
                        break;
                    }
                }
                if (firstRank >= 0) break;
            }

            if (firstRank < 0) return true;

            // 嘗試刻子：同點數任三種花色，且必須包含第一張牌。
            List<int> suitsWithRank = new List<int>();
            for (int s = 0; s < 4; s++)
            {
                if (counts[firstRank, s] > 0) suitsWithRank.Add(s);
            }

            if (suitsWithRank.Count >= 3 && suitsWithRank.Contains(firstSuit))
            {
                for (int a = 0; a < suitsWithRank.Count; a++)
                {
                    for (int b = a + 1; b < suitsWithRank.Count; b++)
                    {
                        for (int c = b + 1; c < suitsWithRank.Count; c++)
                        {
                            int[] suits = { suitsWithRank[a], suitsWithRank[b], suitsWithRank[c] };
                            if (!suits.Contains(firstSuit)) continue;

                            foreach (int s in suits) counts[firstRank, s]--;
                            if (CanFormMelds(counts)) return true;
                            foreach (int s in suits) counts[firstRank, s]++;
                        }
                    }
                }
            }

            // 嘗試順子：同花色連續三張。
            if (firstRank <= 10 && counts[firstRank + 1, firstSuit] > 0 && counts[firstRank + 2, firstSuit] > 0)
            {
                counts[firstRank, firstSuit]--;
                counts[firstRank + 1, firstSuit]--;
                counts[firstRank + 2, firstSuit]--;

                if (CanFormMelds(counts)) return true;

                counts[firstRank, firstSuit]++;
                counts[firstRank + 1, firstSuit]++;
                counts[firstRank + 2, firstSuit]++;
            }

            return false;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 保留事件函式，避免 Designer 既有事件找不到方法。
        }

        private void button1_Click(object sender, EventArgs e)
        {
            btnBet_Click(sender, e);
        }
    }
}
