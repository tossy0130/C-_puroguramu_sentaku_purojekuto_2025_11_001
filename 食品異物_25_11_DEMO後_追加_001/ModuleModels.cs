using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 食品異物_25_11_DEMO後_追加_001
{
    // １つの「処理の塊」= モジュールの定義（ライブラリ側）
    public class ModuleDefinition
    {
        public Guid Id { get; set; } = Guid.NewGuid(); // モジュールの一意な識別子
        public string Title { get; set; } // モジュールのタイトル
        public string Code { get; set; } // モジュールのコード

        public Func<string> Func { get; set; } // 実行可能な関数
    }

    // 実行パイプライン上の1ステップ
    public class ModuleInstance
    {
        public ModuleDefinition Definition { get; set; } // モジュールの定義

        // 画面に出す用
        public string DisplayTitle => Definition?.Title ?? "タイトル未設定";
    }
}
