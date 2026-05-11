namespace DiskSpaceWatcher
{
    partial class SettingsDialog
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
            RunOnStartupCheckBox = new CheckBox();
            AlertSoundInput = new TextBox();
            AlertImageInput = new TextBox();
            label1 = new Label();
            label2 = new Label();
            AlertSoundDialogButton = new Button();
            AlertImageDialogButton = new Button();
            label3 = new Label();
            AlertSizeLimit = new TextBox();
            ConfirmSettingsButton = new Button();
            CancelSettingsButton = new Button();
            label4 = new Label();
            DriveSelection = new CheckedListBox();
            SuspendLayout();
            // 
            // RunOnStartupCheckBox
            // 
            RunOnStartupCheckBox.AutoSize = true;
            RunOnStartupCheckBox.Location = new Point(12, 12);
            RunOnStartupCheckBox.Name = "RunOnStartupCheckBox";
            RunOnStartupCheckBox.Size = new Size(104, 19);
            RunOnStartupCheckBox.TabIndex = 0;
            RunOnStartupCheckBox.Text = "Run on startup";
            RunOnStartupCheckBox.UseVisualStyleBackColor = true;
            // 
            // AlertSoundInput
            // 
            AlertSoundInput.Location = new Point(12, 61);
            AlertSoundInput.Name = "AlertSoundInput";
            AlertSoundInput.Size = new Size(253, 23);
            AlertSoundInput.TabIndex = 1;
            // 
            // AlertImageInput
            // 
            AlertImageInput.Location = new Point(12, 105);
            AlertImageInput.Name = "AlertImageInput";
            AlertImageInput.Size = new Size(253, 23);
            AlertImageInput.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 43);
            label1.Name = "label1";
            label1.Size = new Size(68, 15);
            label1.TabIndex = 3;
            label1.Text = "Alert sound";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 87);
            label2.Name = "label2";
            label2.Size = new Size(68, 15);
            label2.TabIndex = 4;
            label2.Text = "Alert image";
            // 
            // AlertSoundDialogButton
            // 
            AlertSoundDialogButton.Location = new Point(271, 60);
            AlertSoundDialogButton.Name = "AlertSoundDialogButton";
            AlertSoundDialogButton.Size = new Size(28, 23);
            AlertSoundDialogButton.TabIndex = 5;
            AlertSoundDialogButton.Text = "...";
            AlertSoundDialogButton.UseVisualStyleBackColor = true;
            AlertSoundDialogButton.Click += AlertSoundDialogButton_Click;
            // 
            // AlertImageDialogButton
            // 
            AlertImageDialogButton.Location = new Point(271, 104);
            AlertImageDialogButton.Name = "AlertImageDialogButton";
            AlertImageDialogButton.Size = new Size(28, 23);
            AlertImageDialogButton.TabIndex = 6;
            AlertImageDialogButton.Text = "...";
            AlertImageDialogButton.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 131);
            label3.Name = "label3";
            label3.Size = new Size(195, 15);
            label3.TabIndex = 8;
            label3.Text = "Warn when available space is below";
            // 
            // AlertSizeLimit
            // 
            AlertSizeLimit.Location = new Point(12, 149);
            AlertSizeLimit.Name = "AlertSizeLimit";
            AlertSizeLimit.Size = new Size(253, 23);
            AlertSizeLimit.TabIndex = 7;
            // 
            // ConfirmSettingsButton
            // 
            ConfirmSettingsButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            ConfirmSettingsButton.Location = new Point(437, 314);
            ConfirmSettingsButton.Name = "ConfirmSettingsButton";
            ConfirmSettingsButton.Size = new Size(75, 23);
            ConfirmSettingsButton.TabIndex = 13;
            ConfirmSettingsButton.Text = "OK";
            ConfirmSettingsButton.UseVisualStyleBackColor = true;
            ConfirmSettingsButton.Click += ConfirmSettingsButton_Click;
            // 
            // CancelSettingsButton
            // 
            CancelSettingsButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            CancelSettingsButton.Location = new Point(356, 314);
            CancelSettingsButton.Name = "CancelSettingsButton";
            CancelSettingsButton.Size = new Size(75, 23);
            CancelSettingsButton.TabIndex = 14;
            CancelSettingsButton.Text = "Cancel";
            CancelSettingsButton.UseVisualStyleBackColor = true;
            CancelSettingsButton.Click += CancelSettingsButton_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(310, 9);
            label4.Name = "label4";
            label4.Size = new Size(99, 15);
            label4.TabIndex = 16;
            label4.Text = "Drives to monitor";
            // 
            // DriveSelection
            // 
            DriveSelection.FormattingEnabled = true;
            DriveSelection.Location = new Point(311, 27);
            DriveSelection.Name = "DriveSelection";
            DriveSelection.Size = new Size(201, 274);
            DriveSelection.TabIndex = 17;
            // 
            // SettingsDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 349);
            Controls.Add(DriveSelection);
            Controls.Add(label4);
            Controls.Add(CancelSettingsButton);
            Controls.Add(ConfirmSettingsButton);
            Controls.Add(label3);
            Controls.Add(AlertSizeLimit);
            Controls.Add(AlertImageDialogButton);
            Controls.Add(AlertSoundDialogButton);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(AlertImageInput);
            Controls.Add(AlertSoundInput);
            Controls.Add(RunOnStartupCheckBox);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SettingsDialog";
            ShowInTaskbar = false;
            Text = "Settings";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox RunOnStartupCheckBox;
        private TextBox AlertSoundInput;
        private TextBox AlertImageInput;
        private Label label1;
        private Label label2;
        private Button AlertSoundDialogButton;
        private Button AlertImageDialogButton;
        private Label label3;
        private TextBox AlertSizeLimit;
        private Button ConfirmSettingsButton;
        private Button CancelSettingsButton;
        private Label label4;
        private CheckedListBox DriveSelection;
    }
}
