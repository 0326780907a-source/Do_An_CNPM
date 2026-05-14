using cnpm_qlkho.DAL;

namespace cnpm_qlkho.BLL
{
    public class BLL_QuenMatKhau
    {
        Dal_QuenMK dal = new Dal_QuenMK();

        public string DoiMatKhau(string user, string newPass, string confirmPass)
        {
            if (string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(newPass) ||
                string.IsNullOrWhiteSpace(confirmPass))
            {
                return "empty";
            }

            if (newPass != confirmPass)
            {
                return "notmatch";
            }

            return dal.CapNhatMatKhau(user, newPass);
        }
    }
}