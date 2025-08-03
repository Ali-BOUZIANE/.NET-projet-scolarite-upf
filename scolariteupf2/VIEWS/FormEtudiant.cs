using scolariteupf2.CONTROLLERS;
using scolariteupf2.Data;
using scolariteupf2.Models;
using scolariteupf2.REPOSITORY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace scolariteupf2.VIEWS
{
    public partial class FormEtudiant : Form
    {
        private EtudiantController _controller;

        public FormEtudiant()
        {
            InitializeComponent();

            var context = new ScolariteDbContext();
            var unitOfWork = new UnitOfWork(context);
            _controller = new EtudiantController(unitOfWork);

            ChargerFilieres();     // ✅ charger ComboBox filière
            ChargerEtudiants();    // ✅ charger étudiants dans DataGridView
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            try
            {
                var etudiant = new Etudiant
                {
                    Nom = txtNom.Text,
                    Prenom = txtPrenom.Text,
                    Email = txtEmail.Text,
                    Telephone = txtTelephone.Text,
                    DateNaissance = dtpDateNaissance.Value,
                    FiliereId = (int)cmbFiliere.SelectedValue  // ✅ utiliser ComboBox
                };

                _controller.AjouterEtudiant(etudiant);
                MessageBox.Show("Étudiant ajouté avec succès !");
                ChargerEtudiants();
                ViderChamps();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + (ex.InnerException?.InnerException?.Message ?? ex.Message));
            }
        }

        private void ChargerEtudiants()
        {
            var liste = _controller.GetEtudiants();
            dgvEtudiants.DataSource = liste.Select(e => new
            {
                e.EtudiantId,
                e.Nom,
                e.Prenom,
                e.Email,
                e.Telephone,
                e.DateNaissance,
                e.FiliereId,
                Filiere = e.Filiere?.Nom
            }).ToList();
        }

        private void ChargerFilieres()
        {
            using (var context = new ScolariteDbContext())
            {
                var filieres = context.Filieres.ToList();
                cmbFiliere.DataSource = filieres;
                cmbFiliere.DisplayMember = "Nom";
                cmbFiliere.ValueMember = "FiliereId";
            }
        }

        private void ViderChamps()
        {
            txtNom.Text = "";
            txtPrenom.Text = "";
            txtEmail.Text = "";
            txtTelephone.Text = "";
            dtpDateNaissance.Value = DateTime.Today;
            cmbFiliere.SelectedIndex = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // inutile si tu utilises cmbFiliere directement
        }

        private void FormEtudiant_Load(object sender, EventArgs e)
        {
            // tout est déjà géré dans le constructeur
        }
    }
}
