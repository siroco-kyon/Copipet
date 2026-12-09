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
        }

        protected override void OnLoad(EventArgs e)
        {
            ArrangeControls();
            base.OnLoad(e); // ここで親ウィンドウの中央に置かれる

            // 画面に収まらない環境では、最小サイズ（内容欄4行ぶん）まで縮めて作業領域に収める
            DialogPlacement.FitToWorkingArea(this, MinimumSize);
        }

        /// <summary>
        /// 部品の配置と画面の大きさを、100% 表示時の値に拡大率を掛けて決める（トップ画面と同じ方式）。
        /// Windows Forms の自動拡大に任せていたら、拡大率 150% の環境でウィンドウと部品の大きさが合わず、
        /// 「保存」「戻る」が見えなくなったため。
        /// 先に画面の大きさを決めてから部品を置く（逆だと、下端・右端に追従する部品が動いてしまう）。
        /// </summary>
        private void ArrangeControls()
        {
            const int margin = 12, width = 480, contentHeight = 250;
            const int buttonWidth = 88, buttonHeight = 32, buttonGap = 6, minWidth = 320;
            float scale = DialogPlacement.MeasureScale(this);
            int S(int value) => (int)Math.Round(value * scale);

            int titleTop = S(margin) + labelTitle.Height + S(5);
            int labelContentTop = titleTop + textTitle.Height + S(11);
            int contentTop = labelContentTop + labelContent.Height + S(5);
            int buttonTop = contentTop + S(contentHeight + margin);
            int inner = S(width - margin * 2);

            Size frame = Size - ClientSize; // タイトルバーと枠
            ClientSize = new Size(S(width), buttonTop + S(buttonHeight + margin));

            labelTitle.Location = new Point(S(margin), S(margin));
            textTitle.SetBounds(S(margin), titleTop, inner, textTitle.Height);
            labelContent.Location = new Point(S(margin), labelContentTop);
            textContent.SetBounds(S(margin), contentTop, inner, S(contentHeight));
            buttonBack.SetBounds(S(width - margin - buttonWidth), buttonTop, S(buttonWidth), S(buttonHeight));
            buttonSave.SetBounds(buttonBack.Left - S(buttonGap + buttonWidth), buttonTop, S(buttonWidth), S(buttonHeight));

            // 小さくしても、内容欄の4行ぶんと「保存」「戻る」は残る大きさまで
            MinimumSize = frame + new Size(S(minWidth), contentTop + Font.Height * 4 + S(margin + buttonHeight + margin));
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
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
