using System;
using System.Windows;
using FM23LiveEditor.Services;

namespace FM23LiveEditor
{
    public partial class MainWindow : Window
    {
        private readonly ProcessService _proc;
        private readonly MemoryService _mem;
        private readonly OffsetMap _offsets;

        public MainWindow()
        {
            InitializeComponent();
            _proc = new ProcessService("fm");
            _mem = new MemoryService();
            _offsets = OffsetMap.LoadFrom("Assets/offsets.json");
        }

        private void Attach_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var p = _proc.Attach();
                _mem.Bind(p);
                ProcessStatus.Text = $"Attached → PID {p.Id}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Attach failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Detach_Click(object sender, RoutedEventArgs e)
        {
            _mem.Detach();
            _proc.Detach();
            ProcessStatus.Text = "Not attached";
        }

        private void SetBalance_Click(object sender, RoutedEventArgs e)
        {
            if (!_mem.IsBound) { MessageBox.Show("Attach first."); return; }
            if (!int.TryParse(ClubIdBox.Text, out var clubId)) { MessageBox.Show("Invalid Club ID"); return; }
            if (!long.TryParse(BalanceBox.Text, out var newBalance)) { MessageBox.Show("Invalid balance"); return; }

            try
            {
                var addr = _offsets.ResolveClubBalanceAddress(_mem, clubId);
                _mem.WriteInt64(addr, newBalance);
                MessageBox.Show($"Balance set to £{newBalance:N0} for club {clubId}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Write failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Plus10M_Click(object sender, RoutedEventArgs e) => AdjustBalance(10_000_000);
        private void Minus10M_Click(object sender, RoutedEventArgs e) => AdjustBalance(-10_000_000);

        private void AdjustBalance(long delta)
        {
            if (!_mem.IsBound) { MessageBox.Show("Attach first."); return; }
            if (!int.TryParse(ClubIdBox.Text, out var clubId)) { MessageBox.Show("Invalid Club ID"); return; }

            try
            {
                var addr = _offsets.ResolveClubBalanceAddress(_mem, clubId);
                var cur = _mem.ReadInt64(addr);
                _mem.WriteInt64(addr, cur + delta);
                MessageBox.Show($"Balance updated: £{cur:N0} → £{cur + delta:N0}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Adjust failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
