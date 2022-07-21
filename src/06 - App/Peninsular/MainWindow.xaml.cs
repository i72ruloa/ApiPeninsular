using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Agsw.Peninsular.Models.QueryAnalyzer.Security;
using Peninsular.UserControls;
using Peninsular.UserControls.QueryAnalyzer;
using Peninsular.Windows;

namespace Peninsular
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		private readonly ActionTabViewModal Vmd;
		private bool panelMenuStatus;
		private User _user;

		public MainWindow()
		{
			InitializeComponent();

			this.Title = "Peninsular - v2.00";

			Container.Visibility = Visibility.Collapsed;

			Settings.GetInstance();
			Settings.LoadInstance(Top, Left, Width, Height);
			var settings = Settings.GetInstance();
			WindowState = settings.WindowState;
			Top = settings.Top;
			Left = settings.Left;
			Width = settings.Width;
			Height = settings.Height;
			btnMenu.IsChecked = settings.MenuExpanded;
			panelMenuStatus = btnMenu.IsChecked.Value;

			Vmd = new ActionTabViewModal();
			ActionTabs.ItemsSource = Vmd.Tabs;
			Vmd.Populate(false, "Home", "Inicio", new Home());
		}

		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			this.Opacity = 0.5;
			_user = Login.ShowWindow();
			if (_user == null)
			{
				this.Close();
				return;
			}

			var authorizationPicking = false;
			var authorizationinventories = false;
			var authorizationrequirements = false;
			var authorizationqueryAnalyzer = false;

			TitlePicking.Visibility = Visibility.Collapsed;
			TitleInventory.Visibility = Visibility.Collapsed;
			TitleRequirement.Visibility = Visibility.Collapsed;
			TitleQueryAnalyzer.Visibility = Visibility.Collapsed;

			RbPickingPrepare.Visibility = Visibility.Collapsed;
			RbPickingCheck.Visibility = Visibility.Collapsed;
			RbInventory.Visibility = Visibility.Collapsed;
			RbExtensionList.Visibility = Visibility.Collapsed;
			RbExtensionExt.Visibility = Visibility.Collapsed;
			RbExtensionConfig.Visibility = Visibility.Collapsed;
			RbExtensionCustomer.Visibility = Visibility.Collapsed;
			RbExtensionSimulator.Visibility = Visibility.Collapsed;
			RbGroups.Visibility = Visibility.Collapsed;
			RbQueries.Visibility = Visibility.Collapsed;
			RbLists.Visibility = Visibility.Collapsed;
			RbConnections.Visibility = Visibility.Collapsed;
			RbUsers.Visibility = Visibility.Collapsed;
			RbStatistics.Visibility = Visibility.Collapsed;
			RbScheduler.Visibility = Visibility.Collapsed;

			foreach (var authorization in _user.Authorizations)
			{
				switch (authorization.Function)
				{
					case "PICKINGS_PREPARE":
						authorizationPicking = true;
						RbPickingPrepare.Visibility = Visibility.Visible;
						break;
					case "PICKINGS_CHECK":
						authorizationPicking = true;
						RbPickingCheck.Visibility = Visibility.Visible;
						break;
					case "INVENTORIES":
						authorizationinventories = true;
						RbInventory.Visibility = Visibility.Visible;
						break;
					case "REQUIREMENTS_LISTS":
						authorizationrequirements = true;
						RbExtensionList.Visibility = Visibility.Visible;
						break;
					case "REQUIREMENTS_EXTENSIONS":
						authorizationrequirements = true;
						RbExtensionExt.Visibility = Visibility.Visible;
						break;
					case "REQUIREMENTS_CONFIGURATION":
						authorizationrequirements = true;
						RbExtensionConfig.Visibility = Visibility.Visible;
						break;
					case "REQUIREMENTS_CLIENTS":
						authorizationrequirements = true;
						RbExtensionCustomer.Visibility = Visibility.Visible;
						break;
					case "REQUIREMENTS_SIMULATOR":
						authorizationrequirements = true;
						RbExtensionSimulator.Visibility = Visibility.Visible;
						break;
					case "QUERY_ANALYZER_GROUPS":
						authorizationqueryAnalyzer = true;
						RbGroups.Visibility = Visibility.Visible;
						break;
					case "QUERY_ANALYZER_QUERIES":
						authorizationqueryAnalyzer = true;
						RbQueries.Visibility = Visibility.Visible;
						break;
					case "QUERY_ANALYZER_LISTS":
						authorizationqueryAnalyzer = true;
						RbLists.Visibility = Visibility.Visible;
						break;
					case "QUERY_ANALYZER_CONNECTIONS":
						authorizationqueryAnalyzer = true;
						RbConnections.Visibility = Visibility.Visible;
						break;
					case "QUERY_ANALYZER_USERS":
						authorizationqueryAnalyzer = true;
						RbUsers.Visibility = Visibility.Visible;
						break;
					case "QUERY_ANALYZER_STATISTICS":
						authorizationqueryAnalyzer = true;
						RbStatistics.Visibility = Visibility.Visible;
						break;
					case "QUERY_ANALYZER_SCHEDULER":
						authorizationqueryAnalyzer = true;
						RbScheduler.Visibility = Visibility.Visible;
						break;
				}
			}

			if (authorizationPicking)
				TitlePicking.Visibility = Visibility.Visible;
			if (authorizationinventories)
				TitleInventory.Visibility = Visibility.Visible;
			if (authorizationrequirements)
				TitleRequirement.Visibility = Visibility.Visible;
			if (authorizationqueryAnalyzer)
				TitleQueryAnalyzer.Visibility = Visibility.Visible;

			TbName.Content = _user.Name;
			Container.Visibility = Visibility.Visible;
			this.Opacity = 1;
		}
		private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
		{
			var settings = Settings.GetInstance();
			if (WindowState != WindowState.Minimized)
				settings.WindowState = WindowState;
			else
				settings.WindowState = WindowState.Normal;
			settings.Top = Top;
			settings.Left = Left;
			settings.Width = Width;
			settings.Height = Height;
			Settings.SaveInstance();
		}
		private void Window_Opacity(object sender, object e)
		{
			if (e is double opacity)
				this.Opacity = opacity;
		}

		private void PanelMenu_MouseEnter(object sender, MouseEventArgs e)
		{
			btnMenu.Visibility = Visibility.Visible;
			if (!btnMenu.IsChecked.Value)
				btnMenu.IsChecked = true;
		}
		private void PanelMenu_MouseLeave(object sender, MouseEventArgs e)
		{
			btnMenu.Visibility = Visibility.Hidden;
			if (!panelMenuStatus)
				btnMenu.IsChecked = false;
		}
		private void PanelMenu_Click(object sender, RoutedEventArgs e)
		{
			if (!panelMenuStatus && !btnMenu.IsChecked.Value)
				btnMenu.IsChecked = true;
			panelMenuStatus = btnMenu.IsChecked.Value;

			var settings = Settings.GetInstance();
			settings.MenuExpanded = btnMenu.IsChecked.Value;
		}

		private void RbPickingPrepare_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			RbPickingPrepare.Cursor = Cursors.Wait;
			var tabItem = Vmd.ExistTab("PickingPrepare");
			if (tabItem == null)
			{
				var pickings = new UserControls.Pickings.PickingPrepare();
				pickings.EhOpacity += Window_Opacity;
				ActionTabs.SelectedItem = Vmd.Populate(false, "PickingPrepare", "Preparación", pickings);
			}
			else
				ActionTabs.SelectedItem = tabItem;
			RbPickingPrepare.Cursor = Cursors.Hand;
		}
		private void RbPickingCheck_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			RbPickingCheck.Cursor = Cursors.Wait;
			var tabItem = Vmd.ExistTab("PickingCheck");
			if (tabItem == null)
			{
				var pickings = new UserControls.Pickings.PickingCheck(_user);
				pickings.EhOpacity += Window_Opacity;
				ActionTabs.SelectedItem = Vmd.Populate(false, "PickingCheck", "Comprobación", pickings);
			}
			else
				ActionTabs.SelectedItem = tabItem;
			RbPickingCheck.Cursor = Cursors.Hand;
		}

		private void RbInventory_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			RbInventory.Cursor = Cursors.Wait;
			var tabItem = Vmd.ExistTab("Inventory");
			if (tabItem == null)
			{
				var inventories = new UserControls.Inventories.Inventories();
				inventories.EhOpacity += Window_Opacity;
				ActionTabs.SelectedItem = Vmd.Populate(false, "Inventory", "Inventario", inventories);
			}
			else
				ActionTabs.SelectedItem = tabItem;
			RbInventory.Cursor = Cursors.Hand;
		}

		private void RbExtensionList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			RbExtensionList.Cursor = Cursors.Wait;
			var tabItem = Vmd.ExistTab("ExtensionList");
			if (tabItem == null)
			{
				var lists = new UserControls.Requirements.Lists();
				lists.EhOpacity += Window_Opacity;
				ActionTabs.SelectedItem = Vmd.Populate(false, "ExtensionList", "Listas", lists);
			}
			else
				ActionTabs.SelectedItem = tabItem;
			RbExtensionList.Cursor = Cursors.Hand;
		}
		private void RbExtensionExt_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			RbExtensionExt.Cursor = Cursors.Wait;
			var tabItem = Vmd.ExistTab("ExtensionExt");
			if (tabItem == null)
			{
				var extensions = new UserControls.Requirements.Extensions();
				extensions.EhOpacity += Window_Opacity;
				ActionTabs.SelectedItem = Vmd.Populate(false, "ExtensionExt", "Extensiones", extensions);
			}
			else
				ActionTabs.SelectedItem = tabItem;
			RbExtensionExt.Cursor = Cursors.Hand;
		}
		private void RbExtensionConfig_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			RbExtensionConfig.Cursor = Cursors.Wait;
			var tabItem = Vmd.ExistTab("ExtensionConfig");
			if (tabItem == null)
			{
				var configurations = new UserControls.Requirements.Configurations();
				configurations.EhOpacity += Window_Opacity;
				ActionTabs.SelectedItem = Vmd.Populate(false, "ExtensionConfig", "Configuración", configurations);
			}
			else
				ActionTabs.SelectedItem = tabItem;
			RbExtensionConfig.Cursor = Cursors.Hand;
		}
		private void RbExtensionCustomer_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			RbExtensionCustomer.Cursor = Cursors.Wait;
			var tabItem = Vmd.ExistTab("ExtensionCustomer");
			if (tabItem == null)
			{
				var requirements = new UserControls.Requirements.Requirements();
				requirements.EhOpacity += Window_Opacity;
				ActionTabs.SelectedItem = Vmd.Populate(false, "ExtensionCustomer", "Clientes", requirements);
			}
			else
				ActionTabs.SelectedItem = tabItem;
			RbExtensionCustomer.Cursor = Cursors.Hand;
		}
		private void RbExtensionSimulator_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			RbExtensionSimulator.Cursor = Cursors.Wait;
			var tabItem = Vmd.ExistTab("ExtensionSimulator");
			if (tabItem == null)
			{
				var simulator = new UserControls.Requirements.Simulator();
				simulator.EhOpacity += Window_Opacity;
				ActionTabs.SelectedItem = Vmd.Populate(false, "ExtensionSimulator", "Simulator", simulator);
			}
			else
				ActionTabs.SelectedItem = tabItem;
			RbExtensionSimulator.Cursor = Cursors.Hand;
		}

		private void RbQueries_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			//RbQueries.Cursor = Cursors.Wait;
			//var tabItem = Vmd.ExistTab("Queries");
			//if (tabItem == null)
			//{
			//	var queries = new Queries();
			//	queries.EhOpacity += Window_Opacity;
			//	ActionTabs.SelectedItem = Vmd.Populate(false, "Queries", "Consultas", queries);
			//}
			//else
			//	ActionTabs.SelectedItem = tabItem;
			//RbQueries.Cursor = Cursors.Hand;
		}
		private void RbLists_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			//RbLists.Cursor = Cursors.Wait;
			//var tabItem = Vmd.ExistTab("Lists");
			//if (tabItem == null)
			//{
			//	var lists = new Lists();
			//	lists.EhOpacity += Window_Opacity;
			//	ActionTabs.SelectedItem = Vmd.Populate(false, "Lists", "Listas", lists);
			//}
			//else
			//	ActionTabs.SelectedItem = tabItem;
			//RbLists.Cursor = Cursors.Hand;
		}
		private void RbConnections_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			//RbConnections.Cursor = Cursors.Wait;
			//var tabItem = Vmd.ExistTab("Connections");
			//if (tabItem == null)
			//{
			//	var connections = new Connections();
			//	connections.EhOpacity += Window_Opacity;
			//	ActionTabs.SelectedItem = Vmd.Populate(false, "Connections", "Conexiones", connections);
			//}
			//else
			//	ActionTabs.SelectedItem = tabItem;
			//RbConnections.Cursor = Cursors.Hand;
		}
		private void RbUsers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			RbUsers.Cursor = Cursors.Wait;
			var tabItem = Vmd.ExistTab("Users");
			if (tabItem == null)
			{
				var users = new Users();
				users.EhOpacity += Window_Opacity;
				ActionTabs.SelectedItem = Vmd.Populate(false, "Users", "Usuarios", users);
			}
			else
				ActionTabs.SelectedItem = tabItem;
			RbUsers.Cursor = Cursors.Hand;
		}
		private void RbStatistics_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{
			//RbStatistics.Cursor = Cursors.Wait;
			//var tabItem = Vmd.ExistTab("Statistics");
			//if (tabItem == null)
			//{
			//	var statistics = new Stadistics();
			//	//statistics.EhOpacity += Window_Opacity;
			//	ActionTabs.SelectedItem = Vmd.Populate(false, "Statistics", "Estadísticas", statistics);
			//}
			//else
			//	ActionTabs.SelectedItem = tabItem;
			//RbStatistics.Cursor = Cursors.Hand;
		}
		private void RbScheduler_MouseDoubleClick(object sender, MouseButtonEventArgs e)
		{

		}

		private void Image_MouseUp(object sender, MouseButtonEventArgs e)
		{
			if (ActionTabs.SelectedItem is ActionTabItem tab && tab.Name != "Home")
			{
				Vmd.Tabs.RemoveAt(ActionTabs.SelectedIndex);
			}
		}

		public class ActionTabItem
		{
			public string Name { get; set; }
			public string Header { get; set; }
			public string Icon { get; set; }
			public UserControl Content { get; set; }
		}

		public class ActionTabViewModal
		{
			public ObservableCollection<ActionTabItem> Tabs { get; set; }

			public ActionTabViewModal()
			{
				Tabs = new ObservableCollection<ActionTabItem>();
			}

			public ActionTabItem Populate(bool forceNew, string name, string header, UserControl userControl)
			{
				if (!forceNew)
				{
					foreach (var item in Tabs)
					{
						if (item.Name == name)
							return item;
					}
				}

				var tab = new ActionTabItem { Name = name, Header = header, Content = userControl };
				if (name != "Home")
					tab.Icon = System.IO.Path.Combine(Environment.CurrentDirectory + "\\Assets\\Icons", "close.png");
				Tabs.Add(tab);
				return tab;
			}

			public ActionTabItem ExistTab(string name)
			{
				foreach (var item in Tabs)
				{
					if (item.Name == name)
						return item;
				}
				return null;
			}
		}
	}
}
