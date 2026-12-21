using CalendrierAvent.Data.Models;
using CalendrierAvent.Data.Models.EnumPersonnalises;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace CalendrierAvent.ViewModels
{
    public class CaseViewModel : ValidableViewModel
    {
        private readonly Case _case;

        /// <summary>
        /// Crée le ViewModel d'une case (liste des cases et formulaire d'ajout)
        /// </summary>
        /// <param name="uneCase">La case du modèle</param>
        public CaseViewModel(Case uneCase)
        {
            _case = uneCase;

            _errors.Add(nameof(Titre), new ObservableCollection<ValidationResult>());
            _errors.Add(nameof(Jour), new ObservableCollection<ValidationResult>());

            Validate(Titre, nameof(Titre));
            Validate(Jour, nameof(Jour));
        }

        public int Id => _case.Id;

        [Required(ErrorMessage ="Ce champ est requis")]
        [Range(1, 24, MinimumIsExclusive = false, MaximumIsExclusive = false, ErrorMessage ="le jour doit être entre 1 et 24")]
        public int Jour
        {
            get => _case.Jour;
            set
            {
                if (_case.Jour != value && Validate(value))
                {
                    _case.Jour = value;
                    RaisePropertyChanged();
                }
            }
        }

        [Required(ErrorMessage = "Ce champ est requis")]
        [MinLength(3, ErrorMessage ="le titre doit faire au moins 3 caractères")]
        [MaxLength(50, ErrorMessage ="Le titre doit faire un maximum de 50 caractères")]
        public string Titre
        {
            get => _case.Titre;
            set
            {
                if (_case.Titre != value && Validate(value))
                {
                    _case.Titre = value;
                    RaisePropertyChanged();
                }
            }
        }

        public string Description
        {
            get => _case.Description;
            set
            {
                if (_case.Description != value)
                {
                    _case.Description = value;
                    RaisePropertyChanged();
                }
            }
        }

        public TypeSurprise Type
        {
            get => _case.Type;
            set
            {
                if (_case.Type != value)
                {
                    _case.Type = value;
                    RaisePropertyChanged();
                }
            }
        }

        public int Points
        {
            get => _case.Points;
            set
            {
                if (_case.Points != value)
                {
                    _case.Points = value;
                    RaisePropertyChanged();
                }
            }
        }

        /// <summary>
        /// Type de surprise sous forme de texte, pour l'affichage dans la liste des cases
        /// </summary>
        public string TypeTexte => _case.Type.ToString();
    }
}
