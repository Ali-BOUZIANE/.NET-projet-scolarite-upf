using scolariteupf2.Models;
using System;
using System.Windows.Forms;

namespace scolariteupf2.VIEWS
{
    public partial class FormDashboard : Form
    {
        private readonly Utilisateur _utilisateur;

        public FormDashboard(Utilisateur utilisateur)
        {
            InitializeComponent();
            _utilisateur = utilisateur;
            lblBienvenue.Text = $"Bienvenue, {_utilisateur.NomUtilisateur} ({_utilisateur.Role})";
            btnUtilisateurs.Visible = _utilisateur.Role == "Admin";
        }

        private void btnEtudiants_Click(object sender, EventArgs e)
        {
            new FormEtudiant().ShowDialog();
        }

        private void btnUtilisateurs_Click(object sender, EventArgs e)
        {
            new FormUtilisateur(_utilisateur).ShowDialog();
        }


        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            this.Hide();
            new FormLogin().Show();
        }
    }
}
