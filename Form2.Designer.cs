namespace LoginApplication;
partial class Form2 {
 private System.ComponentModel.IContainer? components = null;
 protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
 private void InitializeComponent() {
  lblWelcome = new Label();
  btnLogout = new Button();
  btnExit = new Button();
  SuspendLayout();
  lblWelcome.Name = "lblWelcome";
  lblWelcome.Location = new Point(30, 45);
  lblWelcome.Size = new Size(390, 80);
  lblWelcome.TabIndex = 0;
  lblWelcome.Text = "You have successfully logged in!";
  lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
  lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
  btnLogout.Name = "btnLogout";
  btnLogout.Location = new Point(65, 160);
  btnLogout.Size = new Size(140, 40);
  btnLogout.TabIndex = 1;
  btnLogout.Text = "Logout";
  btnLogout.UseVisualStyleBackColor = true;
  btnLogout.Click += btnLogout_Click;
  btnExit.Name = "btnExit";
  btnExit.Location = new Point(245, 160);
  btnExit.Size = new Size(140, 40);
  btnExit.TabIndex = 2;
  btnExit.Text = "Exit";
  btnExit.UseVisualStyleBackColor = true;
  btnExit.Click += btnExit_Click;
  AutoScaleDimensions = new SizeF(7F, 15F);
  AutoScaleMode = AutoScaleMode.Font;
  ClientSize = new Size(450, 260);
  Controls.Add(lblWelcome);
  Controls.Add(btnLogout);
  Controls.Add(btnExit);
  FormBorderStyle = FormBorderStyle.FixedSingle;
  MaximizeBox = false;
  StartPosition = FormStartPosition.CenterScreen;
  Name = "Form2";
  Text = "Logged In";
  ResumeLayout(false);
  PerformLayout();
 }
 private Label lblWelcome = null!;
 private Button btnLogout = null!;
 private Button btnExit = null!;
}
