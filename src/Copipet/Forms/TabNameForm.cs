using System;
using System.Drawing;
using System.Windows.Forms;
using Copipet.Models;
using Copipet.Services;

namespace Copipet.Forms
{
    /// <summary>タブ名の変更画面。Enter または Ctrl+S で保存、Esc で戻る。</summary>
    public partial class TabNameForm : Form
    {
        public string TabName { get; private set; }

        /// <summary>デザイナー用。</summary>
        public TabNameForm()
        {
            InitializeComponent();
        }

        internal TabNameForm(string currentName, Palette palette)
            : this()
        {
            textName.MaxLength = AppData.MaxTabNameLength;
            textName.Text = currentName ?? string.Empty;
            textName.SelectAll();
            ThemeHelper.ApplyToDialog(this, palette, buttonSave);
        }

        protected override void OnLoad(EventArgs e)
        {
            ArrangeControls();
            base.OnLoad(e); // ここで親ウィンドウの中央に置かれる
            // 画面の外やタスクバーの裏にはみ出していれば内側へ動かす（小さい画面なので縮めはしない）
            DialogPlacement.FitToWorkingArea(this, Size);
        }

        /// <summary>
        /// 部品の配置と画面の大きさを、100% 表示時の値に拡大率を掛けて決める（編集画面・トップ画面と同じ方式）。
        /// Windows Forms の自動拡大に任せると、拡大率によってはウィンドウと部品の大きさが合わなくなるため。
        /// </summary>
        private void ArrangeControls()
        {
            const int margin = 12, width = 300, buttonWidth = 88, buttonHeight = 32, buttonGap = 6;
            float scale = DialogPlacement.MeasureScale(this);
            int S(int value) => (int)Math.Round(value * scale);

            int nameTop = S(margin) + labelName.Height + S(5);
            int buttonTop = nameTop + textName.Height + S(15);
            ClientSize = new Size(S(width), buttonTop + S(buttonHeight + margin));

            labelName.Location = new Point(S(margin), S(margin));
            textName.SetBounds(S(margin), nameTop, S(width - margin * 2), textName.Height);
            buttonBack.SetBounds(S(width - margin - buttonWidth), buttonTop, S(buttonWidth), S(buttonHeight));
            buttonSave.SetBounds(buttonBack.Left - S(buttonGap + buttonWidth), buttonTop, S(buttonWidth), S(buttonHeight));
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                Save();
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
            TabName = textName.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
