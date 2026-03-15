namespace RecursionStudy
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        // ボタンのクリックイベント
        private void btnEnable_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            Recursion(groupBox1, cmbTypeName.Text, sender == btnEnable);
        }

        // 再帰呼び出し関数
        private void Recursion(Control parent, string targetTypeName, bool isEnabled, int level = 0)
        {
            foreach (Control control in parent.Controls.Cast<Control>().OrderBy(c => c.Name))
            {
                // コントロールの状態変更と列挙
                if (control.GetType().Name == targetTypeName || targetTypeName == "All")
                {
                    control.ForeColor = (control.Enabled = isEnabled) ? Color.Red : default;
                    richTextBox1.AppendText($"{new string(' ', level * 8)}- {control.Name} ({control.Enabled})\n");
                }

                // 再帰呼び出し
                if (control.Controls.Count > 0)
                    Recursion(control, targetTypeName, isEnabled, level + 1);
            }
        }
    }
}