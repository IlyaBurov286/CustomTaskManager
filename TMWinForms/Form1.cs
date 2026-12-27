using TMCore;

namespace TMWinForms
{
    public partial class Form1 : Form
    {
        private readonly WinApiProcProvider Provider;
        private readonly TaskEngine Engine;

        public Form1()
        {
            InitializeComponent();

            Provider = new WinApiProcProvider();
            Engine = new TaskEngine(Provider);

            textBox2.Text = "installer, updater, setup"; // База
            LoadProcessTree();
        }

        private void LoadProcessTree()
        {
            treeView1.BeginUpdate();
            treeView1.Nodes.Clear();

            var roots = Engine.BuildProcessTree();
            foreach (var root in roots)
            {
                treeView1.Nodes.Add(CreateTreeNode(root));
            }

            treeView1.EndUpdate();
        }
        // СБОР
        private TreeNode CreateTreeNode(ProcessNode procNode)
        {
            var info = procNode.Info;
            string title = $"{info.DisplayName ?? info.Name} (PID: {info.Pid})";

            var uiNode = new TreeNode(title) { Tag = info };

            foreach (var child in procNode.Children)
            {
                uiNode.Nodes.Add(CreateTreeNode(child));
            }

            return uiNode;
        }
        // УИ
        // 
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            SearchProcesses();
        }
        // Обновление
        private void button1_Click(object sender, EventArgs e)
        {
            LoadProcessTree();
        }
        // Парс
        private void button2_Click(object sender, EventArgs e)
        {
            SearchProcesses();
            /*
             * var masks = textBox1.Text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var killed = Engine.PurgeByMasks(masks, Dryrun: true);

            MessageBox.Show($"Найдено целей: {killed.Count}\n" + string.Join("\n", killed.Select(p => p.Name)));
            LoadProcessTree();
            */
        }
        // Описание
        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is not ProcessInfo info)
                return;

            treeView2.Nodes.Clear();
            treeView2.Nodes.Add($"Имя: {info.Name}");
            treeView2.Nodes.Add($"PID: {info.Pid} (Родитель: {info.ParentPid})");
            treeView2.Nodes.Add($"Запущен: {info.StartTime?.ToString("HH:mm:ss") ?? "Неизвестно"}");
            treeView2.Nodes.Add($"Путь: {info.Path ?? "Нет доступа"}");

            var dlls = Provider.GetProcessModules(info.Pid);
            var dllRoot = new TreeNode($"Загруженные DLL ({dlls.Count} шт.)");
            foreach (var dll in dlls)
            {
                dllRoot.Nodes.Add(Path.GetFileName(dll));
            }
            treeView2.Nodes.Add(dllRoot);
        }
        // Забить
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }
        // ЛЕГАСИ КОД
        private int ExecuteMaskPurge()
        {
            var masks = textBox1.Text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (masks.Length == 0)
                return 0;

            var killed = Engine.PurgeByMasks(masks, Dryrun: false);

            if (killed.Count > 0)
            {
                label1.Text = $"[{DateTime.Now:HH:mm:ss}] Убито: {killed.Count} ({killed[0].Name})";
                LoadProcessTree();
            }

            return killed.Count;
        }
        // Без автопарса
        private void button3_Click(object sender, EventArgs e)
        {
            timer1_Tick(sender, e);
        }
        private void treeView2_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }
        // Удаление
        private void button4_Click(object sender, EventArgs e)
        {
            var info = (treeView2.SelectedNode?.Tag as ProcessInfo) ?? (treeView1.SelectedNode?.Tag as ProcessInfo);

            if (info is null)
            {
                MessageBox.Show("Выбрать процесс");
                return;
            }

            if (Provider.KillProcess(info.Pid))
            {
                LoadProcessTree();
                SearchProcesses();
            }
            else
            {
                MessageBox.Show($"Провал {info.Name}");
            }
        }



        // Галочка
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                timer1.Start();
                label1.Text = "Мониторинг: Вкл";
                label1.ForeColor = Color.DarkGreen;
            }
            else
            {
                timer1.Stop();
                label1.Text = "Мониторинг: выкл";
                label1.ForeColor = SystemColors.ControlText;
            }
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            var masks = textBox2.Text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            if (masks.Length == 0) return;

            var killed = Engine.PurgeByMasks(masks, Dryrun: false);

            if (killed.Count > 0)
            {
                label1.Text = $"[{DateTime.Now:HH:mm:ss}] Убито: {killed.Count} шт. ({killed[0].Name}...)";
                LoadProcessTree();
            }
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void SearchProcesses()
        {
            string query = textBox1.Text.Trim();
            treeView2.BeginUpdate();
            treeView2.Nodes.Clear();

            if (string.IsNullOrEmpty(query))
            {
                treeView2.EndUpdate();
                return;
            }

            var matches = Provider.GetAllProcesses().Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||p.Pid.ToString().Contains(query) ||(p.Path?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            treeView2.Nodes.Add($"Найдено {query}: {matches.Count} шт");

            foreach (var info in matches)
            {
                string title = $"{info.DisplayName ?? info.Name} (PID: {info.Pid})";
                var node = new TreeNode(title) { Tag = info };
                treeView2.Nodes.Add(node);
            }
            treeView2.EndUpdate();
            treeView1.SelectedNode = null;

            if (treeView2.Nodes.Count > 1)
            {
                treeView2.SelectedNode = treeView2.Nodes[1];
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
