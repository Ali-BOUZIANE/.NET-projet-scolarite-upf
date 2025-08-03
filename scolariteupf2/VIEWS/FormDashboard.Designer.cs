namespace scolariteupf2.VIEWS
{
    partial class FormDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBienvenue;
        private System.Windows.Forms.Button btnEtudiants;
        private System.Windows.Forms.Button btnUtilisateurs;
        private System.Windows.Forms.Button btnDeconnexion;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBienvenue = new System.Windows.Forms.Label();
            this.btnEtudiants = new System.Windows.Forms.Button();
            this.btnUtilisateurs = new System.Windows.Forms.Button();
            this.btnDeconnexion = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblBienvenue
            // 
            this.lblBienvenue.AutoSize = true;
            this.lblBienvenue.Location = new System.Drawing.Point(30, 30);
            this.lblBienvenue.Name = "lblBienvenue";
            this.lblBienvenue.Size = new System.Drawing.Size(80, 16);
            this.lblBienvenue.TabIndex = 0;
            this.lblBienvenue.Text = "Bienvenue";
            // 
            // btnEtudiants
            // 
            this.btnEtudiants.Location = new System.Drawing.Point(33, 80);
            this.btnEtudiants.Name = "btnEtudiants";
            this.btnEtudiants.Size = new System.Drawing.Size(180, 30);
            this.btnEtudiants.TabIndex = 1;
            this.btnEtudiants.Text = "Gestion des étudiants";
            this.btnEtudiants.UseVisualStyleBackColor = true;
            this.btnEtudiants.Click += new System.EventHandler(this.btnEtudiants_Click);
            // 
            // btnUtilisateurs
            // 
            this.btnUtilisateurs.Location = new System.Drawing.Point(33, 130);
            this.btnUtilisateurs.Name = "btnUtilisateurs";
            this.btnUtilisateurs.Size = new System.Drawing.Size(180, 30);
            this.btnUtilisateurs.TabIndex = 2;
            this.btnUtilisateurs.Text = "Gestion des utilisateurs";
            this.btnUtilisateurs.UseVisualStyleBackColor = true;
            this.btnUtilisateurs.Click += new System.EventHandler(this.btnUtilisateurs_Click);
            // 
            // btnDeconnexion
            // 
            this.btnDeconnexion.Location = new System.Drawing.Point(33, 180);
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(180, 30);
            this.btnDeconnexion.TabIndex = 3;
            this.btnDeconnexion.Text = "Se déconnecter";
            this.btnDeconnexion.UseVisualStyleBackColor = true;
            this.btnDeconnexion.Click += new System.EventHandler(this.btnDeconnexion_Click);
            // 
            // FormDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 250);
            this.Controls.Add(this.btnDeconnexion);
            this.Controls.Add(this.btnUtilisateurs);
            this.Controls.Add(this.btnEtudiants);
            this.Controls.Add(this.lblBienvenue);
            this.Name = "";
        }
    }
}