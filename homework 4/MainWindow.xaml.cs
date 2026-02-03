using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace ParallelCalculator
{
    public partial class MainWindow : Window
    {
        private CancellationTokenSource _sumCts;
        private CancellationTokenSource _diffCts;

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void ComputeSum(int number, CancellationToken token)
        {
            try
            {
                for (int i = 0; i < 10; i++)
                {
                    await Task.Delay(100);
                    if (token.IsCancellationRequested)
                    {
                        Dispatcher.Invoke(() => SumResult.Text = "Вычисление отменено.");
                        return;
                    }
                }
                int result = number + 100;
                Dispatcher.Invoke(() => SumResult.Text = $"Результат: {result}");
            }
            catch (Exception)
            {
                Dispatcher.Invoke(() => SumResult.Text = "Ошибка вычисления.");
            }
            finally
            {
                Dispatcher.Invoke(() =>
                {
                    SumCalculateBtn.IsEnabled = true;
                    SumCancelBtn.IsEnabled = false;
                });
            }
        }

        private async void ComputeDifference(int number, CancellationToken token)
        {
            try
            {
                for (int i = 0; i < 15; i++)
                {
                    await Task.Delay(100);
                    if (token.IsCancellationRequested)
                    {
                        Dispatcher.Invoke(() => DiffResult.Text = "Вычисление отменено.");
                        return;
                    }
                }
                int result = number - 50;
                Dispatcher.Invoke(() => DiffResult.Text = $"Результат: {result}");
            }
            catch (Exception)
            {
                Dispatcher.Invoke(() => DiffResult.Text = "Ошибка вычисления.");
            }
            finally
            {
                Dispatcher.Invoke(() =>
                {
                    DiffCalculateBtn.IsEnabled = true;
                    DiffCancelBtn.IsEnabled = false;
                });
            }
        }

        private void SumButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(SumInput.Text, out int input))
            {
                SumResult.Text = "Ошибка: введите целое число";
                return;
            }

            SumCalculateBtn.IsEnabled = false;
            SumCancelBtn.IsEnabled = true;

            _sumCts = new CancellationTokenSource();
            ThreadPool.QueueUserWorkItem(_ => ComputeSum(input, _sumCts.Token));
        }

        private void SumCancel_Click(object sender, RoutedEventArgs e)
        {
            _sumCts?.Cancel();
            SumCancelBtn.IsEnabled = false;
        }

        private void DiffButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(DiffInput.Text, out int input))
            {
                DiffResult.Text = "Ошибка: введите целое число";
                return;
            }

            DiffCalculateBtn.IsEnabled = false;
            DiffCancelBtn.IsEnabled = true;

            _diffCts = new CancellationTokenSource();
            ThreadPool.QueueUserWorkItem(_ => ComputeDifference(input, _diffCts.Token));
        }
        private void DiffCancel_Click(object sender, RoutedEventArgs e)
        {
            _diffCts?.Cancel();
            DiffCancelBtn.IsEnabled = false;
        }
    }
}
