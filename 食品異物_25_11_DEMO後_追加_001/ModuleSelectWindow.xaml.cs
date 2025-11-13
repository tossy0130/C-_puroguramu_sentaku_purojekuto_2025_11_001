using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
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
    /// ModuleSelectWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class ModuleSelectWindow : Window
    {
        // 選択されたモジュール定義
        public ModuleDefinition SelectedDefinition { get; private set; }

        public ModuleSelectWindow(ObservableCollection<ModuleDefinition> library)
        {
            InitializeComponent();

            // ライブラリを表示
            ModuleList.ItemsSource = library;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            // 選択されたモジュール定義を取得
            SelectedDefinition = ModuleList.SelectedItem as ModuleDefinition;

            // ダイアログ結果を設定して閉じる
            DialogResult = SelectedDefinition != null;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            // ダイアログ結果を設定して閉じる
            DialogResult = false;
        }

        // 選択されたモジュール定義を返すメソッド
        private void ModuleList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (ModuleList.SelectedItem != null)
            {
                Ok_Click(sender, e);
            }
        }


    }
}
