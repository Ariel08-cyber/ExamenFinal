using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using CalendrierAvent.ViewModels;
using CalendrierAvent.Data.Data;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using CalendrierAvent.Data;
using CalendrierAvent.ViewModels.Pages;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CalendrierAvent.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class GestionCasesPage : Page
    {
        private readonly CalendrierAventDbContext _context;

        public GestionCasesViewModel ViewModel { get; }

        public GestionCasesPage()
        {
            _context = new CalendrierAventDbContext();
            ViewModel = new GestionCasesViewModel(new CaseDataProvider(_context));

            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            ViewModel.ChargerCases();
        }

        private void formulaire(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(FormulaireCasePage));
        }
    }
}
