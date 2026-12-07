namespace Sokoban
{
    partial class FormGame
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewField = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            Column10 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewField).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewField
            // 
            dataGridViewField.AllowUserToAddRows = false;
            dataGridViewField.AllowUserToDeleteRows = false;
            dataGridViewField.AllowUserToResizeColumns = false;
            dataGridViewField.AllowUserToResizeRows = false;
            dataGridViewField.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewField.ColumnHeadersVisible = false;
            dataGridViewField.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8, Column9, Column10 });
            dataGridViewField.Location = new Point(20, 20);
            dataGridViewField.MultiSelect = false;
            dataGridViewField.Name = "dataGridViewField";
            dataGridViewField.RowHeadersVisible = false;
            dataGridViewField.RowHeadersWidth = 51;
            dataGridViewField.RowTemplate.Height = 50;
            dataGridViewField.ScrollBars = ScrollBars.None;
            dataGridViewField.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridViewField.Size = new Size(500, 500);
            dataGridViewField.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.HeaderText = "";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.SortMode = DataGridViewColumnSortMode.NotSortable;
            Column1.Width = 50;
            // 
            // Column2
            // 
            Column2.HeaderText = "";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.SortMode = DataGridViewColumnSortMode.NotSortable;
            Column2.Width = 50;
            // 
            // Column3
            // 
            Column3.HeaderText = "";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.SortMode = DataGridViewColumnSortMode.NotSortable;
            Column3.Width = 50;
            // 
            // Column4
            // 
            Column4.HeaderText = "";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.SortMode = DataGridViewColumnSortMode.NotSortable;
            Column4.Width = 50;
            // 
            // Column5
            // 
            Column5.HeaderText = "";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.SortMode = DataGridViewColumnSortMode.NotSortable;
            Column5.Width = 50;
            // 
            // Column6
            // 
            Column6.HeaderText = "";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.SortMode = DataGridViewColumnSortMode.NotSortable;
            Column6.Width = 50;
            // 
            // Column7
            // 
            Column7.HeaderText = "";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.SortMode = DataGridViewColumnSortMode.NotSortable;
            Column7.Width = 50;
            // 
            // Column8
            // 
            Column8.HeaderText = "";
            Column8.MinimumWidth = 6;
            Column8.Name = "Column8";
            Column8.SortMode = DataGridViewColumnSortMode.NotSortable;
            Column8.Width = 50;
            // 
            // Column9
            // 
            Column9.HeaderText = "";
            Column9.MinimumWidth = 6;
            Column9.Name = "Column9";
            Column9.SortMode = DataGridViewColumnSortMode.NotSortable;
            Column9.Width = 50;
            // 
            // Column10
            // 
            Column10.HeaderText = "";
            Column10.MinimumWidth = 6;
            Column10.Name = "Column10";
            Column10.SortMode = DataGridViewColumnSortMode.NotSortable;
            Column10.Width = 50;
            // 
            // FormGame
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(542, 613);
            Controls.Add(dataGridViewField);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "FormGame";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сокобан — уровень";
            ((System.ComponentModel.ISupportInitialize)dataGridViewField).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewField;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
        private DataGridViewTextBoxColumn Column10;
    }
}