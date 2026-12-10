using System;
using System.Drawing;
using System.Windows.Forms;
using Copipet.Models;
using Copipet.Services;

namespace Copipet.Forms
{
    /// <summary>
    /// コピー内容の編集画面。保存で DialogResult.OK、戻る（Esc）で破棄して閉じる。
    /// タイトルと内容を両方空にして保存すると「未登録」に戻る。
    /// </summary>
    public partial class ItemEditForm : Form
    {
        public string ItemTitle { get; private set; }
        public string ItemContent { get; private set; }

        /// <summary>デザイナー用。</summary>
        public ItemEditForm()
        {
            InitializeComponent();
        }

        internal ItemEditForm(string caption, string title, string content, Palette palette)
            : this()
        {
            Text = caption;
            textTitle.MaxLength = AppData.MaxTitleLength;
            textTitle.Text = title ?? string.Empty;
            // 表示用に改行を CRLF に揃える（TextBox は LF だけだと改行されないため）
            textContent.Text = (content ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Replace("\n", "\r\n");
            ThemeHelper.ApplyToDialog(this, palette, buttonSave);

            // 内容欄が何かの理由で伸びても「保存」「戻る」が隠れないよう、ボタンを一番手前に出す
            // （拡大率 150% の環境で、伸びた内容欄がボタンの上に重なって見えなくなっていた）
            buttonSave.BringToFront();
            buttonBack.BringToFront();
        }

        // 配置の値（100% 表示時の px）。拡大率を掛けて使う
        private const int EdgeSpace = 12, DialogWidth = 480, ContentHeight = 250, MinDialogWidth = 320;
        private const int ButtonWidth = 88, ButtonHeight = 32, ButtonGap = 6;
        private const int ButtonAreaHeight = EdgeSpace + ButtonHeight + EdgeSpace;

        /// <summary>画面の拡大率（100%=1.0）。0 のあいだ（読み込み前）は自前の配置をしない。</summary>
        private float _scale;

        private int S(int value)
        {
            return (int)Math.Round(value * _scale);
        }

        protected override void OnLoad(EventArgs e)
        {
            _scale = DialogPlacement.MeasureScale(this);
            SetInitialSize();
            base.OnLoad(e); // ここで親ウィンドウの中央に置かれる

            // 画面に収まらない環境では、最小サイズ（内容欄4行ぶん）まで縮めて作業領域に収める
            DialogPlacement.FitToWorkingArea(this, MinimumSize);
        }

        /// <summary>
        /// 最初の大きさと最小サイズを、100% 表示時の値に拡大率を掛けて決める（トップ画面と同じ方式）。
        /// Windows Forms の自動拡大には任せない。
        /// </summary>
        private void SetInitialSize()
        {
            Size frame = Size - ClientSize; // タイトルバーと枠
            int contentTop = ContentTop();
            ClientSize = new Size(S(DialogWidth), contentTop + S(ContentHeight + ButtonAreaHeight));
            // 小さくしても、内容欄の4行ぶんと「保存」「戻る」は残る大きさまで
            MinimumSize = frame + new Size(S(MinDialogWidth), contentTop + Font.Height * 4 + S(ButtonAreaHeight));
        }

        /// <summary>
        /// 並べ直しのたびに、いまの内側の大きさから全部品の位置を決め直す。
        /// 「保存」「戻る」は必ず右下に置き、内容欄はその上で止める。
        /// これで、内容欄が自分で高さを変えたり、内側が想定より狭かったりしても、ボタンは見える位置に戻る。
        /// </summary>
        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            if (_scale <= 0) return;

            Size client = ClientSize;
            int left = S(EdgeSpace);
            int inner = Math.Max(0, client.Width - S(EdgeSpace * 2));
            int titleTop = S(EdgeSpace) + labelTitle.Height + S(5);
            int labelContentTop = titleTop + textTitle.Height + S(11);
            int contentTop = ContentTop();
            int buttonTop = client.Height - S(EdgeSpace + ButtonHeight);

            labelTitle.Location = new Point(left, S(EdgeSpace));
            textTitle.SetBounds(left, titleTop, inner, textTitle.Height);
            labelContent.Location = new Point(left, labelContentTop);
            textContent.SetBounds(left, contentTop, inner, Math.Max(0, buttonTop - S(EdgeSpace) - contentTop));
            buttonBack.SetBounds(client.Width - S(EdgeSpace + ButtonWidth), buttonTop, S(ButtonWidth), S(ButtonHeight));
            buttonSave.SetBounds(buttonBack.Left - S(ButtonGap + ButtonWidth), buttonTop, S(ButtonWidth), S(ButtonHeight));
        }

        /// <summary>内容欄の上端（タイトル欄・見出しの実際の高さから求める）。</summary>
        private int ContentTop()
        {
            return S(EdgeSpace) + labelTitle.Height + S(5) + textTitle.Height + S(11) + labelContent.Height + S(5);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // 表示した時点の大きさで、もう一度並べ直す（表示までの間に部品の大きさが変わっていても戻す）
            PerformLayout();
            // 未登録ならタイトルから、登録済みなら内容から入力を始める
            if (textTitle.Text.Length == 0) textTitle.Focus();
            else
            {
                textContent.Focus();
                textContent.SelectionStart = textContent.TextLength;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                Save();
                return true;
            }
            if (keyData == (Keys.Control | Keys.A) && ActiveControl is TextBox)
            {
                ((TextBox)ActiveControl).SelectAll();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OnSaveClick(object sender, EventArgs e)
        {
            Save();
        }

        private void Save()
        {
            ItemTitle = textTitle.Text.Trim();
            ItemContent = textContent.Text;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
