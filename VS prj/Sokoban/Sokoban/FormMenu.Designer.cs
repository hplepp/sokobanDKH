namespace Sokoban
{
    partial class FormMenu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelTitle = new Label();
            comboBoxLevelSelect = new ComboBox();
            buttonPlay = new Button();
            buttonQuit = new Button();
            buttonRcrd = new Button();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.Dock = DockStyle.Top;
            labelTitle.Font = new Font("Segoe UI Semibold", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelTitle.Location = new Point(0, 0);
            labelTitle.Margin = new Padding(4, 0, 4, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(462, 98);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Сокобан";
            labelTitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // comboBoxLevelSelect
            // 
            comboBoxLevelSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxLevelSelect.FormattingEnabled = true;
            comboBoxLevelSelect.Items.AddRange(new object[] { "Уровень 1", "Уровень 2", "Уровень 3", "Уровень 4", "Уровень 5" });
            comboBoxLevelSelect.Location = new Point(156, 101);
            comboBoxLevelSelect.Name = "comboBoxLevelSelect";
            comboBoxLevelSelect.Size = new Size(151, 36);
            comboBoxLevelSelect.TabIndex = 1;
            comboBoxLevelSelect.SelectedIndexChanged += comboBoxLevelSelect_SelectedIndexChanged;
            // 
            // buttonPlay
            // 
            buttonPlay.Location = new Point(170, 154);
            buttonPlay.Name = "buttonPlay";
            buttonPlay.Size = new Size(126, 67);
            buttonPlay.TabIndex = 2;
            buttonPlay.Text = "Играть";
            buttonPlay.UseVisualStyleBackColor = true;
            buttonPlay.Click += buttonPlay_Click;
            // 
            // buttonQuit
            // 
            buttonQuit.Location = new Point(170, 325);
            buttonQuit.Name = "buttonQuit";
            buttonQuit.Size = new Size(126, 67);
            buttonQuit.TabIndex = 3;
            buttonQuit.Text = "Выйти";
            buttonQuit.UseVisualStyleBackColor = true;
            // 
            // buttonRcrd
            // 
            buttonRcrd.Location = new Point(170, 239);
            buttonRcrd.Name = "buttonRcrd";
            buttonRcrd.Size = new Size(126, 67);
            buttonRcrd.TabIndex = 4;
            buttonRcrd.Text = "Рекорды";
            buttonRcrd.UseVisualStyleBackColor = true;
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(462, 493);
            Controls.Add(buttonRcrd);
            Controls.Add(buttonQuit);
            Controls.Add(buttonPlay);
            Controls.Add(comboBoxLevelSelect);
            Controls.Add(labelTitle);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "FormMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сокобан — меню";
            Load += FormMenu_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label labelTitle;
        private ComboBox comboBoxLevelSelect;
        private Button buttonPlay;
        private Button buttonQuit;
        private Button buttonRcrd;
    }
}
