using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.ManagerService
{
    public class ErrorMessageBox
    {
        #region Error Messeage
        public static void ErrorAllreadyExist()
        {
            MessageBox.Show("الخدمة التي تريد ادخالها بالفعل موجودة ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        public static void ErrrorEnterALLRequireData()
        {
            MessageBox.Show("أدخل جميع البيانات المطلوبة ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
        public static void ErrrorDatabase(Exception e)
        {
            MessageBox.Show($"{e.Message}\n تحاول ادخال قيمة في حقل لا يقبل نوع البيانات تلك \n مثال :ادخال رقم هاتف خطأ \n  اوادخال حروف في خانة مخصصة للأرقام مثل خانة السعر او العكس \n او تحاول مسح شئ مرتبط ببيانات اخري ", " خطأ من الداتابيز", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
        public static void ErrorSelectProduct()
        {
            MessageBox.Show("حدد الخدمة التي تريد تعديل بياناتها او مسحها", " خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
        public static void ErrorCustum(string Message)
        {
            MessageBox.Show(Message, " خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
        public static void ErrorCustum2(string Message)
        {
            MessageBox.Show(Message, " خطأ", MessageBoxButtons.YesNo, MessageBoxIcon.Error);

        }
        #endregion

    }
}
