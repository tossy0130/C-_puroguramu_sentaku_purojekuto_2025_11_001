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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Media.Effects;

namespace 食品異物_25_11_DEMO後_追加_001
{
    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {

        // 上に表示するパイプライン
        public ObservableCollection<ModuleInstance> Pipeline { get; }
            = new ObservableCollection<ModuleInstance>();

        // ライブラリ（全モジュール一覧）
        public ObservableCollection<ModuleDefinition> Library { get; }
            = new ObservableCollection<ModuleDefinition>();

        public MainWindow()
        {
            InitializeComponent();

            // XAMLの {Binding} 用
            DataContext = this;

            // ======================================
            // テスト用：モジュール　適当　追加処理
            // ======================================
            Library.Add(new ModuleDefinition { Title = "SDK 01", Code = "関数:RunModule1 を実行", Func = RunModule1 });
            Library.Add(new ModuleDefinition { Title = "SDK 02", Code = "if (x > y) {...}" });
            Library.Add(new ModuleDefinition { Title = "SDK 03", Code = "処理A(); 処理B();" });

            Library.Add(new ModuleDefinition
            {
                Title = "画像読み込み処理",
                Code = "ダイアログで画像ファイルを選択し、右側のプレビューに表示します。",
                Func = RunOpenImageDialog
            });


            // パイプラインに積む
            Pipeline.Add(new ModuleInstance { Definition = Library[0] });
            Pipeline.Add(new ModuleInstance { Definition = Library[1] });
            Pipeline.Add(new ModuleInstance { Definition = Library[2] });

            Pipeline.Add(new ModuleInstance { Definition = Library[3] });
        }

        // 「モジュール追加」ボタン：空のステップを追加
        private void AddModule_Click(object sender, RoutedEventArgs e)
        {
            Pipeline.Add(new ModuleInstance());
        }

        // 「ライブラリ編集」ボタン
        private void EditLibrary_Click(object sender, RoutedEventArgs e)
        {
            var win = new ModuleLibraryWindow(Library);
            win.Owner = this;
            win.ShowDialog();
        }

        // 削除ボタン
        private void DeleteSelectedModule_Click(object sender, RoutedEventArgs e)
        {
            if (PipelineListBox.SelectedItem is ModuleInstance instance)
            {
                var result = MessageBox.Show(
                    $"モジュール「{instance.DisplayTitle}」を削除しますか？",
                    "確認",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                {
                    return;
                }

                Pipeline.Remove(instance);
            }
            else
            {
                MessageBox.Show(
                    "削除するモジュールを選択してください。",
                    "情報",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }

        }

        // 各行の変更ボタン
        private void ChangeModule_Click(object sender, RoutedEventArgs e)
        {
            // 押されたボタンのDataContextから、対象のModuleInstanceを取得
            if (sender is Button btn && btn.DataContext is ModuleInstance instance)
            {
                // モジュール選択ダイアログを表示
                var selector = new ModuleSelectWindow(Library);

                // モーダル表示
                selector.Owner = this;

                // ダイアログの結果を確認
                if (selector.ShowDialog() == true)
                {
                    instance.Definition = selector.SelectedDefinition;
                    // 画面更新
                    PipelineListBox.Items.Refresh();
                }
            }
        }

        // 「上から順に実行」ボタン
        private void Run_Click(object sender, RoutedEventArgs e)
        {

            // ========= 初期化処理 =========
            PreviewImage.Source = null;

            // ========= 初期化処理 END =========

            // 実行結果ウィンドウを表示
            var win = new ExecutionResultWindow(Pipeline);
            win.Owner = this;
            win.ShowDialog();
        }

        // ==========================================
        // ====== ドラッグ＆ドロップで並び替え ======
        // ==========================================
        private Point _dragStartPoint;
        private ListBoxItem _draggedItem;

        private void PipelineListBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _dragStartPoint = e.GetPosition(null); // ドラッグ開始位置を記憶
        }

        private void PipelineListBox_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            // 左ボタンが押されていなければ無視
            if (e.LeftButton != MouseButtonState.Pressed)
            {
                return;
            }

            var pos = e.GetPosition(null); // 現在位置

            // 最小移動距離に達しているか確認
            if (Math.Abs(pos.X - _dragStartPoint.X) < SystemParameters.MinimumHorizontalDragDistance &&
               Math.Abs(pos.Y - _dragStartPoint.Y) < SystemParameters.MinimumVerticalDragDistance)
            {
                return; // 最小移動距離に達していない
            }

            var listBox = (ListBox)sender;
            var item = FindAncestor<ListBoxItem>((DependencyObject)e.OriginalSource);

            if(item == null)
            {
                return; // アイテムが見つからない
            }

            // ドラッグ開始
            var instance = (ModuleInstance)item.DataContext;

            // ここから「浮き上がり演出」
            _draggedItem = item;
            _draggedItem.Opacity = 0.6;
            _draggedItem.Effect = new DropShadowEffect
            {
                BlurRadius = 10,
                ShadowDepth = 4,
                Opacity = 0.6
            };

            // ドラッグ＆ドロップの開始
            DragDrop.DoDragDrop(item, instance, DragDropEffects.Move);

            // ドラッグ終了後に元に戻す
            _draggedItem.Opacity = 1.0;
            _draggedItem.Effect = null;
            _draggedItem = null;

        }

        private void PipelineListBox_Drop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(ModuleInstance)))
            {
                return; // ドロップデータがModuleInstanceでない
            }

            // ドロップ先のアイテムを取得
            var sourceItem = (ModuleInstance)e.Data.GetData(typeof(ModuleInstance));

            // ドロップ先のListBoxItemを取得
            var listBox = (ListBox)sender;

            var targetContainer = FindAncestor<ListBoxItem>((DependencyObject)e.OriginalSource);

            if(targetContainer == null)
            {
                return; // ドロップ先が見つからない
            }

            // ドロップ先のModuleInstanceを取得
            var targetItem = (ModuleInstance)targetContainer.DataContext;

            if(sourceItem == targetItem)
            {
                return; // 同じアイテムへのドロップ
            }

            int oldIndex = Pipeline.IndexOf(sourceItem); // 元の位置
            int newIndex = Pipeline.IndexOf(targetItem); // ドロップ先の位置

            // アイテムの移動
            if(oldIndex >= 0 && newIndex >= 0 && oldIndex != newIndex)
            {
                // **************** 移動処理 ****************
                Pipeline.Move(oldIndex, newIndex);
            }
        }

        // ビジュアルツリーを遡って、指定された型の親要素を探すヘルパーメソッド
        private static T FindAncestor<T>(DependencyObject current) where T : DependencyObject
        {
            // ビジュアルツリーを遡って、指定された型の親要素を探す
            while (current != null && !(current is T))
            {
                current = VisualTreeHelper.GetParent(current);
            }
            return current as T; // 見つかった場合はキャストして返す
        }


        // ===== モジュールごとの実際の処理 =====

        // === 関数で登録 ===
        private string RunModule1()
        {
         
            return "モジュール1の関数を実行。OK 判定。";
        }

        #region 処理一覧 01

        // 画像読み込みモジュールの処理
        private string RunOpenImageDialog()
        {
            // ImageLoader を使って、ダイアログから画像を選択
            var (message, image) = ImageLoader.ShowOpenImageDialog();

            // 画像が取得できたら右側のプレビューに表示
            if (image != null)
            {
                PreviewImage.Source = image;
            }

            // 実行結果メッセージを ExecutionResultWindow に返す
            return message;
        }


        #endregion


    }
}
