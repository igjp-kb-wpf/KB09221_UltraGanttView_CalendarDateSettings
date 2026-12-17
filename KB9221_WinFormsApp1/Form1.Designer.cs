namespace KB9221_WinFormsApp1
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.ultraGanttView1 = new Infragistics.Win.UltraWinGanttView.UltraGanttView();
            this.ultraCalendarInfo1 = new Infragistics.Win.UltraWinSchedule.UltraCalendarInfo(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.ultraGanttView1)).BeginInit();
            this.SuspendLayout();
            // 
            // ultraGanttView1
            // 
            this.ultraGanttView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ultraGanttView1.GridSettings.ColumnSettings.GetValue("Constraint").VisiblePosition = 6;
            this.ultraGanttView1.GridSettings.ColumnSettings.GetValue("ConstraintDateTime").VisiblePosition = 7;
            this.ultraGanttView1.GridSettings.ColumnSettings.GetValue("Dependencies").VisiblePosition = 4;
            this.ultraGanttView1.GridSettings.ColumnSettings.GetValue("Deadline").VisiblePosition = 8;
            this.ultraGanttView1.GridSettings.ColumnSettings.GetValue("Duration").VisiblePosition = 1;
            this.ultraGanttView1.GridSettings.ColumnSettings.GetValue("EndDateTime").VisiblePosition = 3;
            this.ultraGanttView1.GridSettings.ColumnSettings.GetValue("Milestone").VisiblePosition = 9;
            this.ultraGanttView1.GridSettings.ColumnSettings.GetValue("Name").VisiblePosition = 0;
            this.ultraGanttView1.GridSettings.ColumnSettings.GetValue("Notes").VisiblePosition = 10;
            this.ultraGanttView1.GridSettings.ColumnSettings.GetValue("PercentComplete").VisiblePosition = 11;
            this.ultraGanttView1.GridSettings.ColumnSettings.GetValue("Resources").VisiblePosition = 5;
            this.ultraGanttView1.GridSettings.ColumnSettings.GetValue("StartDateTime").VisiblePosition = 2;
            this.ultraGanttView1.GridSettings.ColumnSettings.GetValue("RowNumber").VisiblePosition = 12;
            this.ultraGanttView1.Location = new System.Drawing.Point(0, 0);
            this.ultraGanttView1.Name = "ultraGanttView1";
            this.ultraGanttView1.Size = new System.Drawing.Size(1240, 450);
            this.ultraGanttView1.TabIndex = 0;
            this.ultraGanttView1.Text = "ultraGanttView1";
            this.ultraGanttView1.VerticalSplitterMinimumResizeWidth = 10;
            // 
            // ultraCalendarInfo1
            // 
            this.ultraCalendarInfo1.DataBindingsForAppointments.BindingContextControl = this;
            this.ultraCalendarInfo1.DataBindingsForOwners.BindingContextControl = this;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1240, 450);
            this.Controls.Add(this.ultraGanttView1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ultraGanttView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Infragistics.Win.UltraWinGanttView.UltraGanttView ultraGanttView1;
        private Infragistics.Win.UltraWinSchedule.UltraCalendarInfo ultraCalendarInfo1;
    }
}