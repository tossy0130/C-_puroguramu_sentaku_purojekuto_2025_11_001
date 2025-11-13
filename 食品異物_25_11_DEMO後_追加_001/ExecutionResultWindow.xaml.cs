using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace 食品異物_25_11_DEMO後_追加_001
{
    /// <summary>
    /// ExecutionResultWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class ExecutionResultWindow : Window
    {
        public ExecutionResultWindow(IEnumerable<ModuleInstance> pipeline)
        {
            InitializeComponent();

            // パイプラインの内容を表示
            var sb = new StringBuilder();
            int index = 1;

            // 各ステップを表示
            foreach (var step in pipeline)
            {
                if (step?.Definition == null) continue;

                // モジュール定義を取得
                var def = step.Definition;

                sb.AppendLine($"[{index}] モジュール「{def.Title}」実行");
                sb.AppendLine($"    処理内容：{def.Code}");

                if (def.Func != null)
                {
                    try
                    {
                        // ★ 関数を実行
                        string result = def.Func();

                        if (!string.IsNullOrWhiteSpace(result))
                        {
                            sb.AppendLine($"    実行結果：{result}");
                        }
                        else
                        {
                            sb.AppendLine($"    実行結果：（戻り値なし）");
                        }
                    }
                    catch (Exception ex)
                    {
                        sb.AppendLine($"    実行中エラー：{ex.Message}");
                    }
                }
                else
                {
                    sb.AppendLine($"    実行結果：関数未設定");
                }

                sb.AppendLine();
                index++;
            }
        
            // ステップが1つもなかった場合のメッセージ
            if (index == 1)
            {
                sb.AppendLine("【警告】実行可能なモジュールがないです。");
            }

            ResultBox.Text = sb.ToString();
        }
    
    }
}
