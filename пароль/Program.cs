using System;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace PasswordGenerator
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new PasswordForm());
        }
    }

    public class PasswordForm : Form
    {
        private NumericUpDown numLength;
        private CheckBox chkUppercase;
        private CheckBox chkNumbers;
        private CheckBox chkSpecials;
        private Button btnGenerate;
        private Button btnCopy;
        private TextBox txtPassword;

        public PasswordForm()
        {
            InitUI();
        }

        private void InitUI()
        {
            this.Text = "Генератор паролей";
            this.Width = 400;
            this.Height = 280;
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblLength = new Label() { Text = "Длина пароля:", Left = 20, Top = 20, Width = 100 };
            numLength = new NumericUpDown() { Left = 150, Top = 20, Width = 200, Minimum = 4, Maximum = 128, Value = 12 };

            chkUppercase = new CheckBox() { Text = "Заглавные буквы", Left = 150, Top = 50 };
            chkNumbers = new CheckBox() { Text = "Цифры", Left = 150, Top = 80 };
            chkSpecials = new CheckBox() { Text = "Спец. символы", Left = 150, Top = 110 };

            btnGenerate = new Button() { Text = "Сгенерировать", Left = 150, Top = 150, Width = 200 };
            btnGenerate.Click += BtnGenerate_Click;

            txtPassword = new TextBox() { Left = 20, Top = 190, Width = 330, ReadOnly = true };

            btnCopy = new Button() { Text = "Копировать", Left = 270, Top = 150, Width = 100 };
            btnCopy.Click += BtnCopy_Click;

            Controls.Add(lblLength);
            Controls.Add(numLength);
            Controls.Add(chkUppercase);
            Controls.Add(chkNumbers);
            Controls.Add(chkSpecials);
            Controls.Add(btnGenerate);
            Controls.Add(btnCopy);
            Controls.Add(txtPassword);
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            int length = (int)numLength.Value;

            string lower = "abcdefghijklmnopqrstuvwxyz";
            string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string numbers = "0123456789";
            string specials = "!@#$%^&*()-_=+[]{}|;:,.<>?";

            StringBuilder characterSet = new StringBuilder(lower);

            if (chkUppercase.Checked) characterSet.Append(upper);
            if (chkNumbers.Checked) characterSet.Append(numbers);
            if (chkSpecials.Checked) characterSet.Append(specials);

            if (characterSet.Length == 0)
            {
                MessageBox.Show("Выберите хотя бы один тип символов!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtPassword.Text = GenerateSecurePassword(length, characterSet.ToString());
        }

        private void BtnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPassword.Text))
            {
                Clipboard.SetText(txtPassword.Text);
                MessageBox.Show("Пароль скопирован в буфер обмена!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private string GenerateSecurePassword(int length, string validChars)
        {
            char[] password = new char[length];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                byte[] uintBuffer = new byte[sizeof(uint)];

                for (int i = 0; i < length; i++)
                {
                    rng.GetBytes(uintBuffer);
                    uint num = BitConverter.ToUInt32(uintBuffer, 0);
                    password[i] = validChars[(int)(num % (uint)validChars.Length)];
                }
            }

            return new string(password);
        }
    }
}
