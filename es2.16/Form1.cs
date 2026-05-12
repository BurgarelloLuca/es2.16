namespace es2._16
{
    public partial class Form1 : Form
    {
        public CancellationTokenSource cts = new CancellationTokenSource();
        public Form1()
        {
            InitializeComponent();
        }

        async Task DoWorkAsync(CancellationToken token)
        {
            for (int i = 0; i < 100; i++)
            {
                token.ThrowIfCancellationRequested();
                await Task.Delay(200);
            }
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            cts = new CancellationTokenSource(); 
            try
            {
                await DoWorkAsync(cts.Token);
                MessageBox.Show("Terminato");
            }
            catch (OperationCanceledException)
            {
                MessageBox.Show("Operazione annullata");
            }
        }

        private async void btnCancel_Click(object sender, EventArgs e)
        {
            cts.Cancel();
        }
    }
}
