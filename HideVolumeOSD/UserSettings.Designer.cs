namespace HideVolumeOSD
{
    partial class UserSettings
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
            this.groupBoxSize = new System.Windows.Forms.GroupBox();
            this.radioButtonSmall = new System.Windows.Forms.RadioButton();
            this.radioButtonMedium = new System.Windows.Forms.RadioButton();
            this.radioButtonBig = new System.Windows.Forms.RadioButton();
            this.groupBoxStyle = new System.Windows.Forms.GroupBox();
            this.radioButtonLight = new System.Windows.Forms.RadioButton();
            this.radioButtonDark = new System.Windows.Forms.RadioButton();
            this.groupBoxPreview = new System.Windows.Forms.GroupBox();
            this.pictureBoxHidden = new System.Windows.Forms.PictureBox();
            this.pictureBoxShown = new System.Windows.Forms.PictureBox();
            this.labelHidden = new System.Windows.Forms.Label();
            this.labelShown = new System.Windows.Forms.Label();
            this.labelWeight = new System.Windows.Forms.Label();
            this.comboBoxWeight = new System.Windows.Forms.ComboBox();
            this.checkBoxStartup = new System.Windows.Forms.CheckBox();
            this.buttonClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // groupBoxSize
            this.groupBoxSize.Name = "groupBoxSize";
            this.groupBoxSize.Location = new System.Drawing.Point(12, 12);
            this.groupBoxSize.Size = new System.Drawing.Size(110, 100);
            this.groupBoxSize.TabIndex = 0;
            this.groupBoxSize.Text = "Digit size";
            this.Controls.Add(this.groupBoxSize);
            // radioButtonSmall
            this.radioButtonSmall.Name = "radioButtonSmall";
            this.radioButtonSmall.Location = new System.Drawing.Point(12, 22);
            this.radioButtonSmall.Size = new System.Drawing.Size(85, 20);
            this.radioButtonSmall.TabIndex = 1;
            this.radioButtonSmall.Text = "Small";
            this.radioButtonSmall.CheckedChanged += new System.EventHandler(this.appearance_Changed);
            this.groupBoxSize.Controls.Add(this.radioButtonSmall);
            // radioButtonMedium
            this.radioButtonMedium.Name = "radioButtonMedium";
            this.radioButtonMedium.Location = new System.Drawing.Point(12, 46);
            this.radioButtonMedium.Size = new System.Drawing.Size(85, 20);
            this.radioButtonMedium.TabIndex = 2;
            this.radioButtonMedium.Text = "Medium";
            this.radioButtonMedium.CheckedChanged += new System.EventHandler(this.appearance_Changed);
            this.groupBoxSize.Controls.Add(this.radioButtonMedium);
            // radioButtonBig
            this.radioButtonBig.Name = "radioButtonBig";
            this.radioButtonBig.Location = new System.Drawing.Point(12, 70);
            this.radioButtonBig.Size = new System.Drawing.Size(85, 20);
            this.radioButtonBig.TabIndex = 3;
            this.radioButtonBig.Text = "Big";
            this.radioButtonBig.CheckedChanged += new System.EventHandler(this.appearance_Changed);
            this.groupBoxSize.Controls.Add(this.radioButtonBig);
            // groupBoxStyle
            this.groupBoxStyle.Name = "groupBoxStyle";
            this.groupBoxStyle.Location = new System.Drawing.Point(132, 12);
            this.groupBoxStyle.Size = new System.Drawing.Size(110, 100);
            this.groupBoxStyle.TabIndex = 4;
            this.groupBoxStyle.Text = "Style";
            this.Controls.Add(this.groupBoxStyle);
            // radioButtonLight
            this.radioButtonLight.Name = "radioButtonLight";
            this.radioButtonLight.Location = new System.Drawing.Point(12, 22);
            this.radioButtonLight.Size = new System.Drawing.Size(85, 20);
            this.radioButtonLight.TabIndex = 5;
            this.radioButtonLight.Text = "Light";
            this.radioButtonLight.CheckedChanged += new System.EventHandler(this.appearance_Changed);
            this.groupBoxStyle.Controls.Add(this.radioButtonLight);
            // radioButtonDark
            this.radioButtonDark.Name = "radioButtonDark";
            this.radioButtonDark.Location = new System.Drawing.Point(12, 46);
            this.radioButtonDark.Size = new System.Drawing.Size(85, 20);
            this.radioButtonDark.TabIndex = 6;
            this.radioButtonDark.Text = "Dark";
            this.radioButtonDark.CheckedChanged += new System.EventHandler(this.appearance_Changed);
            this.groupBoxStyle.Controls.Add(this.radioButtonDark);
            // groupBoxPreview
            this.groupBoxPreview.Name = "groupBoxPreview";
            this.groupBoxPreview.Location = new System.Drawing.Point(252, 12);
            this.groupBoxPreview.Size = new System.Drawing.Size(168, 100);
            this.groupBoxPreview.TabIndex = 7;
            this.groupBoxPreview.Text = "Preview";
            this.Controls.Add(this.groupBoxPreview);
            // pictureBoxHidden
            this.pictureBoxHidden.Name = "pictureBoxHidden";
            this.pictureBoxHidden.Location = new System.Drawing.Point(22, 22);
            this.pictureBoxHidden.Size = new System.Drawing.Size(48, 48);
            this.pictureBoxHidden.TabIndex = 8;
            this.groupBoxPreview.Controls.Add(this.pictureBoxHidden);
            // pictureBoxShown
            this.pictureBoxShown.Name = "pictureBoxShown";
            this.pictureBoxShown.Location = new System.Drawing.Point(98, 22);
            this.pictureBoxShown.Size = new System.Drawing.Size(48, 48);
            this.pictureBoxShown.TabIndex = 9;
            this.groupBoxPreview.Controls.Add(this.pictureBoxShown);
            // labelHidden
            this.labelHidden.Name = "labelHidden";
            this.labelHidden.Location = new System.Drawing.Point(14, 76);
            this.labelHidden.Size = new System.Drawing.Size(64, 16);
            this.labelHidden.TabIndex = 10;
            this.labelHidden.Text = "Bar hidden";
            this.labelHidden.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.groupBoxPreview.Controls.Add(this.labelHidden);
            // labelShown
            this.labelShown.Name = "labelShown";
            this.labelShown.Location = new System.Drawing.Point(90, 76);
            this.labelShown.Size = new System.Drawing.Size(64, 16);
            this.labelShown.TabIndex = 11;
            this.labelShown.Text = "Bar shown";
            this.labelShown.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.groupBoxPreview.Controls.Add(this.labelShown);
            // labelWeight
            this.labelWeight.Name = "labelWeight";
            this.labelWeight.Location = new System.Drawing.Point(12, 128);
            this.labelWeight.Size = new System.Drawing.Size(75, 16);
            this.labelWeight.TabIndex = 12;
            this.labelWeight.Text = "Font weight:";
            this.Controls.Add(this.labelWeight);
            // comboBoxWeight
            this.comboBoxWeight.Name = "comboBoxWeight";
            this.comboBoxWeight.Location = new System.Drawing.Point(92, 125);
            this.comboBoxWeight.Size = new System.Drawing.Size(150, 21);
            this.comboBoxWeight.TabIndex = 13;
            this.comboBoxWeight.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxWeight.Items.AddRange(new object[] { "Light", "Regular", "Semibold", "Bold" });
            this.comboBoxWeight.SelectedIndexChanged += new System.EventHandler(this.appearance_Changed);
            this.Controls.Add(this.comboBoxWeight);
            // checkBoxStartup
            this.checkBoxStartup.Name = "checkBoxStartup";
            this.checkBoxStartup.Location = new System.Drawing.Point(12, 160);
            this.checkBoxStartup.Size = new System.Drawing.Size(220, 20);
            this.checkBoxStartup.TabIndex = 14;
            this.checkBoxStartup.Text = "Start with Windows";
            this.checkBoxStartup.CheckedChanged += new System.EventHandler(this.checkBoxStartup_CheckedChanged);
            this.Controls.Add(this.checkBoxStartup);
            // buttonClose
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Location = new System.Drawing.Point(345, 160);
            this.buttonClose.Size = new System.Drawing.Size(75, 23);
            this.buttonClose.TabIndex = 15;
            this.buttonClose.Text = "Close";
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            this.Controls.Add(this.buttonClose);
            // UserSettings
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(432, 195);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UserSettings";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Settings";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxSize;
        private System.Windows.Forms.RadioButton radioButtonSmall;
        private System.Windows.Forms.RadioButton radioButtonMedium;
        private System.Windows.Forms.RadioButton radioButtonBig;
        private System.Windows.Forms.GroupBox groupBoxStyle;
        private System.Windows.Forms.RadioButton radioButtonLight;
        private System.Windows.Forms.RadioButton radioButtonDark;
        private System.Windows.Forms.GroupBox groupBoxPreview;
        private System.Windows.Forms.PictureBox pictureBoxHidden;
        private System.Windows.Forms.PictureBox pictureBoxShown;
        private System.Windows.Forms.Label labelHidden;
        private System.Windows.Forms.Label labelShown;
        private System.Windows.Forms.Label labelWeight;
        private System.Windows.Forms.ComboBox comboBoxWeight;
        private System.Windows.Forms.CheckBox checkBoxStartup;
        private System.Windows.Forms.Button buttonClose;
    }
}
