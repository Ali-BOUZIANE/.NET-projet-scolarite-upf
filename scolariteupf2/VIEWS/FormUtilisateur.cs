using scolariteupf2.CONTROLLERS;
using scolariteupf2.Data;
using scolariteupf2.Models;
using scolariteupf2.REPOSITORY;
using System;
using System.Linq;
using System.Windows.Forms;

namespace scolariteupf2.VIEWS
{
    public partial class FormUtilisateur : Form
    {
        private UtilisateurController _controller;
        private Utilisateur _selectedUtilisateur;

        public FormUtilisateur(Utilisateur utilisateurConnecte)
        {
            InitializeComponent();

            if (utilisateurConnecte.Role != "Admin")
            {
                MessageBox.Show("Accès réservé aux administrateurs.", "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            var context = new ScolariteDbContext();
            var unitOfWork = new UnitOfWork(context);
            _controller = new UtilisateurController(unitOfWork);

            cmbRole.Items.AddRange(new[] { "Admin", "Agent" });
            cmbRole.SelectedIndex = 0;

            ChargerUtilisateurs();
        }

        private void ChargerUtilisateurs()
        {
            dgvUtilisateurs.DataSource = _controller.GetAllUtilisateurs().ToList();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            string nom = txtNomUtilisateur.Text.Trim();
            string mdp = txtMotDePasse.Text.Trim();
            string role = cmbRole.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(mdp))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existant = _controller.GetAllUtilisateurs().FirstOrDefault(u => u.NomUtilisateur == nom);
            if (existant != null)
            {
                MessageBox.Show("Ce nom d'utilisateur existe déjà.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var utilisateur = new Utilisateur
            {
                NomUtilisateur = nom,
                MotDePasse = mdp,
                Role = role
            };

            _controller.AjouterUtilisateur(utilisateur);
            MessageBox.Show("Utilisateur ajouté avec succès !");
            ChargerUtilisateurs();
            ViderChamps();
        }

        private void dgvUtilisateurs_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUtilisateurs.CurrentRow?.DataBoundItem is Utilisateur utilisateur)
            {
                _selectedUtilisateur = utilisateur;
                txtNomUtilisateur.Text = utilisateur.NomUtilisateur;
                txtMotDePasse.Text = utilisateur.MotDePasse;
                cmbRole.SelectedItem = utilisateur.Role;
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (_selectedUtilisateur == null)
            {
                MessageBox.Show("Aucun utilisateur sélectionné.");
                return;
            }

            string nom = txtNomUtilisateur.Text.Trim();
            string mdp = txtMotDePasse.Text.Trim();
            string role = cmbRole.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(mdp))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existant = _controller.GetAllUtilisateurs().FirstOrDefault(u =>
                u.NomUtilisateur == nom && u.UtilisateurId != _selectedUtilisateur.UtilisateurId);

            if (existant != null)
            {
                MessageBox.Show("Un autre utilisateur possède déjà ce nom.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _selectedUtilisateur.NomUtilisateur = nom;
            _selectedUtilisateur.MotDePasse = mdp;
            _selectedUtilisateur.Role = role;

            _controller.ModifierUtilisateur(_selectedUtilisateur);
            MessageBox.Show("Utilisateur modifié avec succès !");
            ChargerUtilisateurs();
            ViderChamps();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (_selectedUtilisateur == null) return;

            var confirm = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cet utilisateur ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                _controller.SupprimerUtilisateur(_selectedUtilisateur.UtilisateurId);
                MessageBox.Show("Utilisateur supprimé.");
                ChargerUtilisateurs();
                ViderChamps();
            }
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            string recherche = txtRecherche.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(recherche))
            {
                ChargerUtilisateurs();
                return;
            }

            var resultat = _controller
                .GetAllUtilisateurs()
                .Where(u => u.NomUtilisateur.ToLower().Contains(recherche))
                .ToList();

            dgvUtilisateurs.DataSource = resultat;
        }

        private void ViderChamps()
        {
            txtNomUtilisateur.Clear();
            txtMotDePasse.Clear();
            cmbRole.SelectedIndex = 0;
            _selectedUtilisateur = null;
        }
    }
}
