using System;
using System.Collections.Generic;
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
using System.Collections.ObjectModel;

namespace 食品異物_25_11_DEMO後_追加_001
{
    /// <summary>
    /// ModuleLibraryWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class ModuleLibraryWindow : Window
    {
        private readonly ObservableCollection<ModuleDefinition> _library;


        public ModuleLibraryWindow(ObservableCollection<ModuleDefinition> library)
        {
            InitializeComponent();

            // ライブラリを表示
            _library = library;

            // ライブラリを表示
            ModuleList.ItemsSource = _library;
        }

        private void ModuleList_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if(ModuleList.SelectedItem is ModuleDefinition def)
            {
                // 詳細表示を更新
                TitleBox.Text = def.Title;

                // コード表示を更新
                CodeBox.Text = def.Code;
            }
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            var def = new ModuleDefinition { Title = "新しいモジュール" };
            // 新しいモジュール定義を作成
            _library.Add(def);

            // リストで選択状態にする
            ModuleList.SelectedItem = def;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if(ModuleList.SelectedItem is ModuleDefinition def)
            {
                // 編集内容を保存
                def.Title = TitleBox.Text;

                // コードも保存
                def.Code = CodeBox.Text;

                // リストを更新
                ModuleList.Items.Refresh();
            }
        }

    }
}
