namespace GamingDiscordBot
{
    partial class ModuleManagerForm
    {
        private System.ComponentModel.IContainer components = null;

        private CheckBox chkProfiles;
        private CheckBox chkLeveling;
        private CheckBox chkLfg;
        private CheckBox chkGiveaways;
        private CheckBox chkModeration;
        private Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            chkProfiles = new CheckBox();
            chkLeveling = new CheckBox();
            chkLfg = new CheckBox();
            chkGiveaways = new CheckBox();
            chkModeration = new CheckBox();
            btnSave = new Button();

            SuspendLayout();

            Text = "Module Manager";
            ClientSize = new Size(420, 360);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(15, 15, 20);
            ForeColor = Color.White;

            var title = new Label
            {
                Text = "Bot Modules",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Location = new Point(25, 20),
                Size = new Size(300, 45)
            };
            Controls.Add(title);

            chkProfiles.Text = "Profiles Module";
            chkProfiles.Location = new Point(30, 90);
            chkProfiles.Size = new Size(250, 30);
            Controls.Add(chkProfiles);

            chkLeveling.Text = "Leveling / XP Module";
            chkLeveling.Location = new Point(30, 130);
            chkLeveling.Size = new Size(250, 30);
            Controls.Add(chkLeveling);

            chkLfg.Text = "Looking For Group Module";
            chkLfg.Location = new Point(30, 170);
            chkLfg.Size = new Size(250, 30);
            Controls.Add(chkLfg);

            chkGiveaways.Text = "Giveaways Module";
            chkGiveaways.Location = new Point(30, 210);
            chkGiveaways.Size = new Size(250, 30);
            Controls.Add(chkGiveaways);

            chkModeration.Text = "Moderation Module";
            chkModeration.Location = new Point(30, 250);
            chkModeration.Size = new Size(250, 30);
            Controls.Add(chkModeration);

            btnSave.Text = "Save Modules";
            btnSave.Location = new Point(30, 300);
            btnSave.Size = new Size(160, 38);
            btnSave.BackColor = Color.FromArgb(70, 110, 255);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Click += btnSave_Click;
            Controls.Add(btnSave);

            ResumeLayout(false);
        }
    }
}