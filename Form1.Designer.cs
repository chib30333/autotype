namespace AutoTyperWinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtScript;
        private System.Windows.Forms.NumericUpDown numDelaySeconds;
        private System.Windows.Forms.NumericUpDown numCharDelayMs;
        private System.Windows.Forms.Label lblDelay;
        private System.Windows.Forms.Label lblCharDelay;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblHint;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtScript = new System.Windows.Forms.TextBox();
            this.numDelaySeconds = new System.Windows.Forms.NumericUpDown();
            this.numCharDelayMs = new System.Windows.Forms.NumericUpDown();
            this.lblDelay = new System.Windows.Forms.Label();
            this.lblCharDelay = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numDelaySeconds)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCharDelayMs)).BeginInit();
            this.SuspendLayout();

            this.txtScript.Location = new System.Drawing.Point(12, 12);
            this.txtScript.Multiline = true;
            this.txtScript.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtScript.Name = "txtScript";
            this.txtScript.Size = new System.Drawing.Size(760, 320);
            this.txtScript.TabIndex = 0;

            this.lblDelay.AutoSize = true;
            this.lblDelay.Location = new System.Drawing.Point(12, 348);
            this.lblDelay.Name = "lblDelay";
            this.lblDelay.Size = new System.Drawing.Size(146, 15);
            this.lblDelay.TabIndex = 10;
            this.lblDelay.Text = "Start delay (seconds):";

            this.numDelaySeconds.Location = new System.Drawing.Point(170, 346);
            this.numDelaySeconds.Minimum = 0;
            this.numDelaySeconds.Maximum = 60;
            this.numDelaySeconds.Value = 3;
            this.numDelaySeconds.Name = "numDelaySeconds";
            this.numDelaySeconds.Size = new System.Drawing.Size(80, 23);
            this.numDelaySeconds.TabIndex = 1;

            this.lblCharDelay.AutoSize = true;
            this.lblCharDelay.Location = new System.Drawing.Point(270, 348);
            this.lblCharDelay.Name = "lblCharDelay";
            this.lblCharDelay.Size = new System.Drawing.Size(131, 15);
            this.lblCharDelay.TabIndex = 11;
            this.lblCharDelay.Text = "Per-char delay (ms):";

            this.numCharDelayMs.Location = new System.Drawing.Point(410, 346);
            this.numCharDelayMs.Minimum = 0;
            this.numCharDelayMs.Maximum = 1000;
            this.numCharDelayMs.Value = 45;
            this.numCharDelayMs.Name = "numCharDelayMs";
            this.numCharDelayMs.Size = new System.Drawing.Size(90, 23);
            this.numCharDelayMs.TabIndex = 2;

            this.btnStart.Location = new System.Drawing.Point(520, 343);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(120, 28);
            this.btnStart.TabIndex = 3;
            this.btnStart.Text = "Start Typing";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);

            this.btnStop.Location = new System.Drawing.Point(652, 343);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(120, 28);
            this.btnStop.TabIndex = 4;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);

            this.lblHint.AutoSize = true;
            this.lblHint.Location = new System.Drawing.Point(12, 385);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(726, 30);
            this.lblHint.TabIndex = 12;
            this.lblHint.Text =
                "Tokens: {ENTER} {TAB} {BACKSPACE} {CTRL+V} {CTRL+A} {CTRL+C} {CTRL+X} {DELAY:500}\r\n" +
                "Tip: Put text in clipboard to test Ctrl+V. Click target app during the start delay.";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 431);
            this.Controls.Add(this.txtScript);
            this.Controls.Add(this.lblDelay);
            this.Controls.Add(this.numDelaySeconds);
            this.Controls.Add(this.lblCharDelay);
            this.Controls.Add(this.numCharDelayMs);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.lblHint);
            this.Name = "Form1";
            this.Text = "Auto Typer (InputSimulator)";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numDelaySeconds)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCharDelayMs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}