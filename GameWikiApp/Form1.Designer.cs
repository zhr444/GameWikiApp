namespace GameWikiApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) { components.Dispose(); }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnMobs = new System.Windows.Forms.Button();
            this.btnBiomes = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnItems = new System.Windows.Forms.Button();
            this.btnBuilding = new System.Windows.Forms.Button();
            this.btnEquipment = new System.Windows.Forms.Button();
            this.btnNature = new System.Windows.Forms.Button();
            this.btnPlayer = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // btnMobs
            this.btnMobs.Location = new System.Drawing.Point(20, 20);
            this.btnMobs.Name = "btnMobs";
            this.btnMobs.Size = new System.Drawing.Size(165, 50);
            this.btnMobs.Text = "Мобы";

            // btnBiomes
            this.btnBiomes.Location = new System.Drawing.Point(200, 20);
            this.btnBiomes.Name = "btnBiomes";
            this.btnBiomes.Size = new System.Drawing.Size(165, 50);
            this.btnBiomes.Text = "Биомы";

            // btnLoad
            this.btnLoad.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnLoad.Location = new System.Drawing.Point(380, 20);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(165, 50);
            this.btnLoad.Text = "Инфо";
            this.btnLoad.UseVisualStyleBackColor = false;

            // btnItems
            this.btnItems.Location = new System.Drawing.Point(20, 85);
            this.btnItems.Name = "btnItems";
            this.btnItems.Size = new System.Drawing.Size(165, 50);
            this.btnItems.Text = "Предметы";

            // btnBuilding
            this.btnBuilding.Location = new System.Drawing.Point(200, 85);
            this.btnBuilding.Name = "btnBuilding";
            this.btnBuilding.Size = new System.Drawing.Size(165, 50);
            this.btnBuilding.Text = "Строительство";

            // btnEquipment
            this.btnEquipment.Location = new System.Drawing.Point(20, 150);
            this.btnEquipment.Name = "btnEquipment";
            this.btnEquipment.Size = new System.Drawing.Size(165, 50);
            this.btnEquipment.Text = "Экипировка";

            // btnNature
            this.btnNature.Location = new System.Drawing.Point(200, 150);
            this.btnNature.Name = "btnNature";
            this.btnNature.Size = new System.Drawing.Size(165, 50);
            this.btnNature.Text = "Природа";

            // btnPlayer
            this.btnPlayer.Location = new System.Drawing.Point(20, 215);
            this.btnPlayer.Name = "btnPlayer";
            this.btnPlayer.Size = new System.Drawing.Size(165, 50);
            this.btnPlayer.Text = "Игрок";

            // btnExit
            this.btnExit.BackColor = System.Drawing.Color.LightCoral;
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(380, 215);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(165, 50);
            this.btnExit.Text = "Выход";
            this.btnExit.UseVisualStyleBackColor = false;

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(570, 310);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnPlayer);
            this.Controls.Add(this.btnNature);
            this.Controls.Add(this.btnEquipment);
            this.Controls.Add(this.btnBuilding);
            this.Controls.Add(this.btnItems);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnBiomes);
            this.Controls.Add(this.btnMobs);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Главное меню";
            this.ResumeLayout(false);
        }

        public System.Windows.Forms.Button btnMobs;
        public System.Windows.Forms.Button btnBiomes;
        public System.Windows.Forms.Button btnLoad;
        public System.Windows.Forms.Button btnItems;
        public System.Windows.Forms.Button btnBuilding;
        public System.Windows.Forms.Button btnEquipment;
        public System.Windows.Forms.Button btnNature;
        public System.Windows.Forms.Button btnPlayer;
        public System.Windows.Forms.Button btnExit;
    }
}