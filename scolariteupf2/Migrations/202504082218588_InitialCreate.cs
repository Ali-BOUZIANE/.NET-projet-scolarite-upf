namespace scolariteupf2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Enseignants",
                c => new
                    {
                        EnseignantId = c.Int(nullable: false, identity: true),
                        Nom = c.String(nullable: false),
                        Prenom = c.String(nullable: false),
                        Email = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.EnseignantId);
            
            CreateTable(
                "dbo.Etudiants",
                c => new
                    {
                        EtudiantId = c.Int(nullable: false, identity: true),
                        Nom = c.String(nullable: false),
                        Prenom = c.String(nullable: false),
                        DateNaissance = c.DateTime(nullable: false),
                        Email = c.String(nullable: false),
                        Telephone = c.String(nullable: false),
                        FiliereId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.EtudiantId)
                .ForeignKey("dbo.Filieres", t => t.FiliereId)
                .Index(t => t.FiliereId);
            
            CreateTable(
                "dbo.Filieres",
                c => new
                    {
                        FiliereId = c.Int(nullable: false, identity: true),
                        Nom = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.FiliereId);
            
            CreateTable(
                "dbo.UEs",
                c => new
                    {
                        UEId = c.Int(nullable: false, identity: true),
                        Nom = c.String(nullable: false),
                        Credits = c.Int(nullable: false),
                        FiliereId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.UEId)
                .ForeignKey("dbo.Filieres", t => t.FiliereId)
                .Index(t => t.FiliereId);
            
            CreateTable(
                "dbo.Inscriptions",
                c => new
                    {
                        InscriptionId = c.Int(nullable: false, identity: true),
                        EtudiantId = c.Int(nullable: false),
                        UEId = c.Int(nullable: false),
                        Annee = c.String(nullable: false),
                        Semestre = c.String(nullable: false),
                        Note = c.Single(),
                    })
                .PrimaryKey(t => t.InscriptionId)
                .ForeignKey("dbo.Etudiants", t => t.EtudiantId)
                .ForeignKey("dbo.UEs", t => t.UEId)
                .Index(t => t.EtudiantId)
                .Index(t => t.UEId);
            
            CreateTable(
                "dbo.Utilisateurs",
                c => new
                    {
                        UtilisateurId = c.Int(nullable: false, identity: true),
                        NomUtilisateur = c.String(nullable: false),
                        MotDePasse = c.String(nullable: false),
                        Role = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.UtilisateurId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Inscriptions", "UEId", "dbo.UEs");
            DropForeignKey("dbo.Inscriptions", "EtudiantId", "dbo.Etudiants");
            DropForeignKey("dbo.UEs", "FiliereId", "dbo.Filieres");
            DropForeignKey("dbo.Etudiants", "FiliereId", "dbo.Filieres");
            DropIndex("dbo.Inscriptions", new[] { "UEId" });
            DropIndex("dbo.Inscriptions", new[] { "EtudiantId" });
            DropIndex("dbo.UEs", new[] { "FiliereId" });
            DropIndex("dbo.Etudiants", new[] { "FiliereId" });
            DropTable("dbo.Utilisateurs");
            DropTable("dbo.Inscriptions");
            DropTable("dbo.UEs");
            DropTable("dbo.Filieres");
            DropTable("dbo.Etudiants");
            DropTable("dbo.Enseignants");
        }
    }
}
