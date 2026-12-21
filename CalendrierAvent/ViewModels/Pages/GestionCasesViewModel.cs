using CalendrierAvent.Data.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace CalendrierAvent.ViewModels.Pages
{
    public class GestionCasesViewModel
    {
        private ICaseDataProvider _caseDataProvider;

        public ObservableCollection<CaseViewModel> Cases { get; }

        public string nombreCases => $"{Cases.Count} cases";

        public GestionCasesViewModel(ICaseDataProvider caseDataProvider)
        {
            _caseDataProvider = caseDataProvider;
            Cases = new ObservableCollection<CaseViewModel>();
        }

        public void ChargerCases()
        {
            Cases.Clear();

            foreach (CaseViewModel uneCase in Cases) 
            { 
                Cases.Add(uneCase);
            }
        }
    }
}
