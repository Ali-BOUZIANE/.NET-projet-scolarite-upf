using scolariteupf2.CONTROLLERS;
using scolariteupf2.Data;
using scolariteupf2.Models;
using scolariteupf2.REPOSITORY;
using System;
using System.Windows.Forms;

namespace scolariteupf2.VIEWS
{
    public partial class FormLogin : Form
    {
        private UtilisateurController _controller;

        public FormLogin()
        {
            InitializeComponent();

            var context = new ScolariteDbContext();
            var unitOfWork = new UnitOfWork(context);
            _controller = new UtilisateurController(unitOfWork);
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            string username = txtNomUtilisateur.Text;
            string password = txtMotDePasse.Text;

            Utilisateur utilisateur = _controller.GetUtilisateur(username, password);

            if (utilisateur != null)
            {
                MessageBox.Show("Bienvenue " + utilisateur.NomUtilisateur + " (" + utilisateur.Role + ")", "Connexion réussie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                new FormDashboard(utilisateur).Show(); // tu pourras ouvrir autre form ici
            }
            else
            {
                MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnCreerCompte_Click(object sender, EventArgs e)
        {
            var registerForm = new FormRegister();
            registerForm.ShowDialog();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
