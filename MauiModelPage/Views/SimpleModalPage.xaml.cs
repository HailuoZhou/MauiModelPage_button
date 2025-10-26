using System;
using Microsoft.Maui.Controls;

namespace MauiModelPage.Views
{
    public partial class SimpleModalPage : ContentPage
    {
        public SimpleModalPage()
        {
            InitializeComponent();
        }

        private async void OnCloseClicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
        }
    }
}
