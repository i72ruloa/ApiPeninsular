using Picking.ViewModels;
using Picking.Views;
using Picking.Views.Inventories;
using System;
using System.Collections.Generic;
using Xamarin.Forms;

namespace Picking
{
    public partial class AppShell : Xamarin.Forms.Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ItemDetailPage), typeof(ItemDetailPage));
            Routing.RegisterRoute(nameof(NewItemPage), typeof(NewItemPage));
            Routing.RegisterRoute(nameof(ItemsPage), typeof(ItemsPage));

            Routing.RegisterRoute(nameof(Pickings2CustomersPage), typeof(Pickings2CustomersPage));
            Routing.RegisterRoute(nameof(Pickings2OrdersPage), typeof(Pickings2OrdersPage));
            Routing.RegisterRoute(nameof(Pickings2RequirementsPage), typeof(Pickings2RequirementsPage));
            Routing.RegisterRoute(nameof(PickingsWorkPage), typeof(PickingsWorkPage));
            Routing.RegisterRoute(nameof(PickingsDeliveriesPage), typeof(PickingsDeliveriesPage));
            Routing.RegisterRoute(nameof(PickingsDeliveriesLinesPage), typeof(PickingsDeliveriesLinesPage));
            Routing.RegisterRoute(nameof(PickingsTicketsPage), typeof(PickingsTicketsPage));
            Routing.RegisterRoute(nameof(InventoriesWorkPage), typeof(InventoriesWorkPage));
            Routing.RegisterRoute(nameof(InventoriesReadPage), typeof(InventoriesReadPage));
            Routing.RegisterRoute(nameof(TicketsPage), typeof(TicketsPage));
            Routing.RegisterRoute(nameof(TestPage), typeof(TestPage));
        }

        //private async void OnMenuItemClicked(object sender, EventArgs e)
        //{
        //    await Shell.Current.GoToAsync("//LoginPage");
        //}
    }
}
