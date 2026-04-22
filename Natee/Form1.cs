//using Natee.Models;
using Natee.Models;
using Natee.Services;

namespace Natee
{
    public partial class Home : Form
    {
        private NateeDbContext context = new NateeDbContext();
        public Home()
        {
            InitializeComponent();

        }






        private void clearData()
        {
            UserName.Text = "";
            Password.Text = "";
        }




        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }



        private void ActiveUserText_Click_1(object sender, EventArgs e)
        {
            UserName.Focus();
        }

        private void ActivePasswordText_Click(object sender, EventArgs e)
        {
            Password.Focus();
        }

        private void UserName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Password.Focus();
            }
        }

        private void Password_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                login_Click_1(sender, e);
            }
        }

        private void login_Click_1(object sender, EventArgs e)
        {
            // basic validation
            if (string.IsNullOrWhiteSpace(UserName.Text) || string.IsNullOrWhiteSpace(Password.Text))
            {
                MessageBox.Show("الرجاء إدخال اسم المستخدم وكلمة المرور.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var user = context.Users.FirstOrDefault(u => u.UserName == UserName.Text && u.PasswordHash == Password.Text);
                if (user != null)
                {
                    // Successful login
                    Session.CurrentUser = user;
                    MessageBox.Show("تم تسجيل الدخول بنجاح.", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clearData();
                    // Proceed to dashboard
                    this.Hide();
                    DashBoard dashboard = new DashBoard();
                    dashboard.ShowDialog();

                    // when dashboard closes, show login again if not authenticated
                    if (!Session.IsAuthenticated)
                    {
                        this.Show();
                    }
                    else
                    {
                        Application.Exit();
                    }
                }
                else
                {
                    MessageBox.Show("اسم مستخدم أو كلمة مرور غير صحيحة.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء محاولة تسجيل الدخول: " + ex.Message);
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Home_Load(object sender, EventArgs e)
        {

        }
    }
}
