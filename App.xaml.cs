using Microsoft.Extensions.DependencyInjection;

namespace caldasS2
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new VIews.vRegistro());
        }
    }
}