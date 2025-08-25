namespace TetrisWinForms
{
    partial class SettingsForm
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
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "SettingsForm";
        }

        public Dictionary<string, Keys> KeyBindings { get; private set; }

        private TextBox txtLeft, txtRight, txtDown, txtRotate, txtHardDrop, txtHold, txtCounterRotate;
        private Button btnSave;

        public SettingsForm(Dictionary<string, Keys> currentBindings)
        {
            this.KeyPreview = true;
            KeyBindings = new Dictionary<string, Keys>(currentBindings);

            this.Text = "Settings - Key Bindings";
            this.Size = new System.Drawing.Size(300, 400);

            int y = 20;

            void AddKeyBox(string name, out TextBox txt)
            {
                var lbl = new Label { Text = name, Location = new System.Drawing.Point(10, y), Width = 100 };
                txt = new TextBox { Location = new System.Drawing.Point(120, y), Width = 100 };
                this.Controls.Add(lbl);
                this.Controls.Add(txt);
                y += 35;
            }

            void AttachKeyPressHandler(TextBox txt)
            {
                txt.KeyDown += (s, e) =>
                {
                    e.SuppressKeyPress = true;
                    txt.Text = e.KeyCode.ToString();
                };
            }

            AddKeyBox("Left", out txtLeft);
            AddKeyBox("Right", out txtRight);
            AddKeyBox("Down", out txtDown);
            AddKeyBox("Rotate", out txtRotate);
            AddKeyBox("HardDrop", out txtHardDrop);
            AddKeyBox("Hold", out txtHold);
            AddKeyBox("Counter Rotate", out txtCounterRotate);

            AttachKeyPressHandler(txtLeft);
            AttachKeyPressHandler(txtRight);
            AttachKeyPressHandler(txtDown);
            AttachKeyPressHandler(txtRotate);
            AttachKeyPressHandler(txtHardDrop);
            AttachKeyPressHandler(txtHold);
            AttachKeyPressHandler(txtCounterRotate);

            txtLeft.Text = KeyBindings["Left"].ToString();
            txtRight.Text = KeyBindings["Right"].ToString();
            txtDown.Text = KeyBindings["Down"].ToString();
            txtRotate.Text = KeyBindings["Rotate"].ToString();
            txtHardDrop.Text = KeyBindings["HardDrop"].ToString();
            txtHold.Text = KeyBindings["Hold"].ToString();
            txtCounterRotate.Text = KeyBindings[KeyBindings.ContainsKey("RotateCounter") ? "RotateCounter" : "Rotate"].ToString();

            btnSave = new Button { Text = "Save", Location = new System.Drawing.Point(100, y), Width = 80 };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            KeyBindings["Left"] = (Keys)Enum.Parse(typeof(Keys), txtLeft.Text);
            KeyBindings["Right"] = (Keys)Enum.Parse(typeof(Keys), txtRight.Text);
            KeyBindings["Down"] = (Keys)Enum.Parse(typeof(Keys), txtDown.Text);
            KeyBindings["Rotate"] = (Keys)Enum.Parse(typeof(Keys), txtRotate.Text);
            KeyBindings["HardDrop"] = (Keys)Enum.Parse(typeof(Keys), txtHardDrop.Text);
            KeyBindings["Hold"] = (Keys)Enum.Parse(typeof(Keys), txtHold.Text);
            KeyBindings["CounterRotate"] = (Keys)Enum.Parse(typeof(Keys), txtCounterRotate.Text);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }


        #endregion
    }
}

