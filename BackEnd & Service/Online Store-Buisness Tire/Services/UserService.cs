using Online_Store_Buisness_Tire.Interfaces;
using Online_Store_DataAccess_Tire.DataAccessClass;
using  ContractsLayer.OnlineStore.Shared.DTOs;
using Online_Store___Contracts_Layer.Models;
namespace Online_Store_Buisness_Tire.Services
{
    public class UserService : IUserService
    {
        private readonly IUserData _userData;

        // نحقن طبقة البيانات هنا
        public UserService(IUserData userData)
        {
            _userData = userData;
        }

        public async Task<List<clsUserResponse>> GetAllUsersAsync(int pageNumber, int pageSize)
        {
            // يمكنك هنا إضافة أي لوجيك إضافي قبل جلب البيانات إذا لزم الأمر
            return await _userData.GetAllUsersAsync(pageNumber, pageSize);
        }

        public async Task<clsUserModel> GetUserByIdAsync(int id)
        {
            return await _userData.GetUserByUserIDAsync(id);
        }

        public async Task<clsUserModel> GetUserByEmailAsync(string email)
        {
            return await _userData.GetUserByEmailAsync(email);
        }

        // الميثود الأولى: لتسجيل الزبون العادي
        public async Task<int> RegisterCustomerAsync(clsUserRegisterRequest request)
        {
            // 1. تشفير الباسورد
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // 2. تحويل الـ Register DTO إلى كائن الـ Create الأساسي وإجبار الرول على Customer
            var securedRequest = new clsUserCreateRequest(
                request.FullName,
                request.Email,
                hashedPassword,
                "User" // إجبار الرول هنا بشكل آمن
            );

            return await _userData.InsertUserAsync(securedRequest);
        }

        // الميثود الثانية: للآدمن لإضافة مستخدم وتحديد صلاحيته
        public async Task<int> CreateUserByAdminAsync(clsAdminCreateUserRequest request)
        {
            // 1. تشفير الباسورد
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // 2. هنا نأخذ الرول الذي أرسله الآدمن (لأنه مسموح له)
            var securedRequest = new clsUserCreateRequest(
                request.FullName,
                request.Email,
                hashedPassword,
                request.Role
            );

            return await _userData.InsertUserAsync(securedRequest);
        }



        public async Task<bool> UpdateUserProfileAsync(int id, clsUserProfileUpdateRequest request)
        {
            if (id != request.UserID) return false;

            // 1. نجلب بيانات المستخدم الحالية من الداتا بيز لنعرف الرول الأصلي الخاص به
            var currentUser = await _userData.GetUserByUserIDAsync(id);
            if (currentUser == null) return false;

            // 2. نجهز كائن التحديث الأساسي للبيانات الجديدة + الرول القديم كما هو!
            var securedUpdateRequest = new clsUserUpdateRequest(
                request.UserID,
                request.FullName,
                request.Email,
                currentUser.Role // <-- السر هنا: نثبت الرول القديم ولن يتغير
            );

            return await _userData.UpdateUserAsync(securedUpdateRequest);
        }



        // 2. تحديث بيانات المستخدم بواسطة الآدمن
        public async Task<bool> UpdateUserByAdminAsync(int id, clsAdminUserUpdateRequest request)
        {
            if (id != request.UserID) return false;

            // بما أن الآدمن هو من يقوم بالتحديث، نأخذ الرول الذي أرسله في الـ Request
            var updateRequest = new clsUserUpdateRequest(
                request.UserID,
                request.FullName,
                request.Email,
                request.Role
            );

            return await _userData.UpdateUserAsync(updateRequest);
        }



        public async Task<bool> DeleteUserAsync(int id)
        {
            return await _userData.DeleteUserAsync(id);
        }

        public async Task<bool> UpdateUserPasswordAsync(int userId, string newPassword)
        {
            // نشفر الباسورد الجديد قبل التحديث
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
            return await _userData.UpdateUserPasswordAsync(userId, hashedPassword);
        }

        // ميثود للتحقق من الباسورد (تستخدمها لاحقاً في صفحة الـ Login)
        public bool VerifyPassword(string plainPassword, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(plainPassword, hashedPassword);
        }
    }
}