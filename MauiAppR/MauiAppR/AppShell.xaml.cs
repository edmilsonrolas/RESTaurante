namespace MauiAppR
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(PratosPage), typeof(PratosPage));
            Routing.RegisterRoute(nameof(CarrinhoPage), typeof(CarrinhoPage));
        }
    }
}
