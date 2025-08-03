using scolariteupf2.Models;
using scolariteupf2.Data;
using scolariteupf2.CONTROLLERS;
using scolariteupf2.REPOSITORY;
using System;
using System.Windows.Forms;

namespace scolariteupf2.VIEWS
{
    public partial class FormRegister : Form
    {
        private UtilisateurController _controller;

        public FormRegister()
        {
            InitializeComponent();

            var context = new ScolariteDbContext();
            var unitOfWork = new UnitOfWork(context);
            _controller = new UtilisateurController(unitOfWork);

            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Agent");
            cmbRole.SelectedIndex = 0;
        }

        private void btnCreerCompte_Click(object sender, EventArgs e)
        {
            try
            {
                var utilisateur = new Utilisateur
                {
                    NomUtilisateur = txtNomUtilisateur.Text,
                    MotDePasse = txtMotDePasse.Text,
                    Role = cmbRole.SelectedItem.ToString()
                };

                _controller.AjouterUtilisateur(utilisateur);
                MessageBox.Show("Compte créé avec succès !");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + (ex.InnerException?.InnerException?.Message ?? ex.Message));
            }
        }
    }
}
