using System;
using System.Drawing;
using System.Windows.Forms;

namespace Copipet.Forms
{
    /// <summary>
    /// 編集画面などのダイアログを、画面の作業領域（タスクバーを除いた範囲）に収める。
    /// 拡大率・解像度・モニターの組み合わせによっては、親の中央に置いただけでは
    /// 下端が画面の外やタスクバーの裏に出て、一番下の「保存」「戻る」が見えなくなるため。
    /// </summary>
    internal static class DialogPlacement
    {
        /// <summary>画面の拡大率（100%=1.0）。AutoScaleMode.Dpi のフォーム用で、トップ画面と同じ求め方。</summary>
        public static float MeasureScale(Form form)
        {
            try
            {
                float dpi = form.CurrentAutoScaleDimensions.Width;
                if (dpi > 0) return Math.Max(1f, dpi / 96f);
            }
            catch (Exception)
            {
                // 取得できない環境では下の方法で求める
            }
            using (Graphics g = form.CreateGraphics())
            {
                return Math.Max(1f, g.DpiX / 96f);
            }
        }

        /// <summary>
        /// 作業領域より大きければ minimumSize まで縮め、はみ出していれば内側へ動かす。
        /// 縮めても収まらない場合は、タイトルバーが隠れないよう上端を作業領域に合わせる。
        /// </summary>
        public static void FitToWorkingArea(Form form, Size minimumSize)
        {
            Rectangle area = Screen.FromControl(form).WorkingArea;
            Rectangle bounds = form.Bounds;

            int width = Math.Max(minimumSize.Width, Math.Min(bounds.Width, area.Width));
            int height = Math.Max(minimumSize.Height, Math.Min(bounds.Height, area.Height));
            int x = Math.Max(area.Left, Math.Min(bounds.Left, area.Right - width));
            int y = Math.Max(area.Top, Math.Min(bounds.Top, area.Bottom - height));

            Rectangle fitted = new Rectangle(x, y, width, height);
            if (fitted != bounds) form.Bounds = fitted;
        }
    }
}
