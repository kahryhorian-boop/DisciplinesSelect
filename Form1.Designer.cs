namespace DisciplinesSelect
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.checkedListBoxDisc = new System.Windows.Forms.CheckedListBox();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.listBoxSelected = new System.Windows.Forms.ListBox();

            this.SuspendLayout();

            // Label 1
            this.label1.Text = "Виберіть дисципліни:";
            this.label1.Location = new System.Drawing.Point(20, 20);

            // CheckedListBox
            this.checkedListBoxDisc.Location = new System.Drawing.Point(20, 50);
            this.checkedListBoxDisc.Size = new System.Drawing.Size(260, 180);

            // Button Add
            this.buttonAdd.Text = "Додати";
            this.buttonAdd.Location = new System.Drawing.Point(20, 240);
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);

            // Label 2
            this.label2.Text = "Вибрані дисципліни:";
            this.label2.Location = new System.Drawing.Point(20, 280);

            // ListBox Selected
            this.listBoxSelected.Location = new System.Drawing.Point(20, 310);
            this.listBoxSelected.Size = new System.Drawing.Size(260, 150);

            // Form
            this.ClientSize = new System.Drawing.Size(320, 480);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.checkedListBoxDisc);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.listBoxSelected);

            this.Text = "Вибір дисциплін";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckedListBox checkedListBoxDisc;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox listBoxSelected;
    }
}
