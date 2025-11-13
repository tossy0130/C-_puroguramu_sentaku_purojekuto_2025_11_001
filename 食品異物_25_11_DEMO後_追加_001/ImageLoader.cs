using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;


namespace 食品異物_25_11_DEMO後_追加_001
{
    public static class ImageLoader
    {
        /// <summary>
        /// 画像ファイルを開くダイアログを表示して、
        /// 選択された画像とメッセージを返す。
        /// </summary>
        /// 
        public static (string message, BitmapImage image) ShowOpenImageDialog()
        {
            var ofd = new OpenFileDialog
            {
                Title = "画像ファイルを選択してください",
                Filter = "画像ファイル|*.png;*.jpg;*.jpeg;*.bmp;*.gif|すべてのファイル|*.*"
            };

            // ダイアログ表示
            if (ofd.ShowDialog() == true)
            {

                try
                {
                    var bmp = new BitmapImage();
                    bmp.BeginInit(); // 初期化開始
                    bmp.UriSource = new Uri(ofd.FileName); // 画像ファイルのパスを指定
                    bmp.CacheOption = BitmapCacheOption.OnLoad; // ファイルを閉じても画像を保持
                    bmp.EndInit(); // 初期化終了

                    bmp.Freeze(); // 別スレッドからもアクセスできるようにする

                    return ("画像の読み込みに成功しました。", bmp);
                }
                catch (Exception ex)
                {
                    return ($"画像の読み込みに失敗しました: {ex.Message}", null);

                }

            }
            else
            {
                return ("画像の選択はキャンセル。", null);
            }

        }

    }
}
