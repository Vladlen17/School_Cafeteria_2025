using System;
using System.Windows.Forms;
using School.Cafeteria.Manager;

namespace School.Cafeteria
{
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();
            this.AcceptButton = button1; // Enter для авторизации
            textBoxPassword.UseSystemPasswordChar = true; // Скрытие пароля
                                                          // Регистрация
            //Auth.RegisterUser("Admin", "Admin21!", "Admin");

            //Аутентификация
            //if (Auth.Authenticate("admin", "P@ssw0rd123"))
            //{
            //    var role = Auth.GetUserRole("admin");
            //    MessageBox.Show($"Welcome, {role}!");
            //}

            //Смена пароля
            //Auth.UpdatePassword("admin", "NewP@ssw0rd456");
        }

        public enum UserRole
        {
            Cook,
            Chief,
            Admin
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            string password = textBoxPassword.Text;

            // Валидация ввода
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите логин!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxLogin.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPassword.Focus();
                return;
            }

            try
            {
                if (Auth.Authenticate(login, password))
                {
                    ProcessSuccessfulLogin(login);
                }
                else
                {
                    ShowAuthError("Неверный логин или пароль");
                }
            }
            catch (Exception ex)
            {
                ShowAuthError($"Ошибка авторизации: {ex.Message}");
            }
        }

        private void ProcessSuccessfulLogin(string login)
        {
            try
            {
                var roleString = Auth.GetUserRole(login);
                if (!Enum.TryParse(roleString, out UserRole userRole))
                {
                    MessageBox.Show($"Неподдерживаемая роль: {roleString}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.Hide();
                OpenRoleSpecificForm(userRole);
                this.Close();
            }
            catch (Exception ex)
            {
                this.Show();
                ShowAuthError($"Ошибка получения роли: {ex.Message}");
            }
        }

        private void OpenRoleSpecificForm(UserRole role)
        {
            switch (role)
            {
                case UserRole.Cook:
                    ShowForm(new MainForm("Столовая - Повар")
                    { IsCookInterface = true });
                    break;
                case UserRole.Chief:
                    ShowForm(new MainForm("Столовая - Заведующий"));
                    break;
                case UserRole.Admin:
                    ShowForm(new AdminForm());
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(role), role, null);
            }
        }

        private void ShowForm(Form form)
        {
            using (form)
            {
                form.StartPosition = FormStartPosition.CenterScreen;
                form.ShowDialog();
            }
        }
        
        private void ShowAuthError(string message)
        {
            textBoxPassword.Clear();
            textBoxPassword.Focus();
            MessageBox.Show(message, "Ошибка авторизации",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void AuthForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Гарантируем закрытие приложения
            if (Application.OpenForms.Count == 0)
            {
                Application.Exit();
            }
        }
    }
}