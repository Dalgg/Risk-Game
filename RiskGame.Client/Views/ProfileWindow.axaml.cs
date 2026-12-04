using System;
using Avalonia.Controls;
using RiskGame.ViewModels;

namespace RiskGame.Views
{
    public partial class ProfileWindow : Window
    {
        public ProfileWindow()
        {
            InitializeComponent();
        }

        protected override void OnClosed(EventArgs eventArgs)
        {
            if (DataContext is ProfileViewModel profileViewModel)
            {
                profileViewModel.Deactivate();
            }
            base.OnClosed(eventArgs);
        }
    }
}
